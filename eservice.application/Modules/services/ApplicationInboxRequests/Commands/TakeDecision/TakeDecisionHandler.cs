using AutoMapper;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Extensions;
using core.Models.SharedModels;
using Core.Exceptions;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.TakeDecision;

internal sealed class TakeDecisionHandler(
    IUnitOfWork unitOfWork,
    IGenericRepository<ReplyMessage> replyMessagesRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IWorkflowService workflowService,
    IRoleRepository roleRepository,
    IUserRepository userRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<TakeDecisionCommand>
{
    public async Task Handle(TakeDecisionCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        string role = !request.Model.UpgradeToManager
            ? userContext
                .RoleNames.Value.Where(r => RoleNames.RoleRank.ContainsKey(r))
                .OrderByDescending(r => RoleNames.RoleRank[r])
                .First()
            : role = userContext
                .RoleNames.Value.Where(r => RoleNames.RoleRank.ContainsKey(r))
                .OrderBy(r => RoleNames.RoleRank[r])
                .First();

        // Being the step's assignee is not enough: after the applicant resubmits, the workflow also assigns
        // the manager steps to the employee who returned the request.
        if (
            !await workflowService.CanRolesDecideOnCurrentTaskAsync(
                inbox.ProcessInstanceId,
                userContext.RoleNames.Value,
                cancellationToken
            )
        )
            throw new ForbiddenException(ErrorMessages.YOUR_ROLE_CAN_NOT_DECIDE_ON_THIS_STEP);

        // Read before the decision: Flowable's callback moves the request to the next status.
        var wasReturnedForModification =
            inbox.FKStatusId
                is (int)ApplicationRequestStatus.ReturnedForModification
                    or (int)ApplicationRequestStatus.ReturnedForModificationToManager;

        // Save the notes before moving the workflow. If saving fails, the request stays on its current step;
        // saving after the workflow call let a failed save move the request on while the user only saw an error.
        var replyMessage = mapper.Map<ReplyMessage>(request.Model.Message);
        mapper.Map(request.Model, replyMessage);
        await replyMessagesRepository.AddAsync(replyMessage, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            if (request.Model.Decision != Decision.ReturnToEmployee)
                await workflowService.TakeDecicionByProcessInstanceIdAsync(
                    new()
                    {
                        Decision = request.Model.Decision,
                        FinalDecision = request.Model.FinalDecision,
                        UserId = userContext.UserId.Value,
                        Role = role,
                        ProcessInstanceId = inbox.ProcessInstanceId,
                        ExternalMessage = request.Model.Message?.ExternalMessage.ToBase64Utf8(),
                        InternalMessage = request.Model.Message?.InternalMessage.ToBase64Utf8(),
                        ActorRole = role,
                        ActorUserId = userContext.UserId.Value.ToLower(),
                    },
                    cancellationToken
                );

            if (RequiredPickAfterDecision(request, inbox))
            {
                var pickContract = await GetPickContractAsync(
                    request,
                    inbox,
                    role,
                    wasReturnedForModification,
                    cancellationToken
                );
                await workflowService.PickByProcessInstanceIdAsync(pickContract, cancellationToken);
            }
        }
        catch
        {
            // A failed decision leaves no notes behind, as when they were saved last.
            replyMessagesRepository.Remove(replyMessage);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            throw;
        }
    }

    async Task<PickRequestContract> GetPickContractAsync(
        TakeDecisionCommand request,
        ApplicationInboxRequest inbox,
        string actorRole,
        bool wasReturnedForModification,
        CancellationToken cancellationToken = default
    )
    {
        // The pick rewrites Flowable's internalMessage/externalMessage variables, so it must carry the decision's
        // notes; otherwise the log Flowable writes from them (e.g. "approved after modification") loses the notes.
        var pickContract = new PickRequestContract()
        {
            ProcessInstanceId = inbox.ProcessInstanceId,
            RequireLog = true,
            ExternalMessage = request.Model.Message?.ExternalMessage.ToBase64Utf8(),
            InternalMessage = request.Model.Message?.InternalMessage.ToBase64Utf8(),
        };

        if (
            request.Model.Decision == Decision.Approve
            && inbox.EmployeeUserId == userContext.UserId.Value
            && inbox.ManagerLicenceUserId.HasValue()
        )
        {
            pickContract.Role = RoleNames.ManLicName;
            pickContract.UserId = inbox.ManagerLicenceUserId;
            pickContract.ReturnedAfterModification = true;
            pickContract.RequireLog = true;
            pickContract.ActorRole = actorRole;
            pickContract.ActorUserId = userContext.UserId.Value.ToLower();
        }

        if (
            request.Model.Decision == Decision.Approve
            && inbox.EmployeeUserId == userContext.UserId.Value
            && inbox.GeneralManagerUserId.HasValue()
            && !inbox.ManagerLicenceUserId.HasValue()
        )
        {
            pickContract.Role = RoleNames.GenManLicName;
            pickContract.UserId = inbox.GeneralManagerUserId;
            // Sent back by the general manager: log "approved after modification" instead of a plain pick.
            pickContract.ReturnedAfterModification = wasReturnedForModification;
            pickContract.RequireLog = true;
            if (wasReturnedForModification)
            {
                pickContract.ActorRole = actorRole;
                pickContract.ActorUserId = userContext.UserId.Value.ToLower();
            }
        }

        if (
            request.Model.Decision == Decision.Approve
            && inbox.ManagerLicenceUserId == userContext.UserId.Value
            && inbox.GeneralManagerUserId.HasValue()
        )
        {
            pickContract.Role = RoleNames.GenManLicName;
            pickContract.UserId = inbox.GeneralManagerUserId;
            // Sent back by the general manager: log "approved after modification" instead of a plain pick.
            pickContract.ReturnedAfterModification = wasReturnedForModification;
            pickContract.RequireLog = true;
            pickContract.ActorRole = actorRole;
            pickContract.ActorUserId = userContext.UserId.Value.ToLower();
        }

        if (request.Model.Decision == Decision.ReturnToEmployee)
        {
            var targetAssignee = await applicationRequestSharedService.GetTargetAssigneeForReturnToHimAsync(
                userContext.UserId.Value,
                inbox,
                cancellationToken
            );

            pickContract.Role = targetAssignee.Role.RoleName;
            pickContract.UserId = targetAssignee.User.Id.ToLower();
            pickContract.ReturnedForModification = true;
            pickContract.RequireLog = true;
            pickContract.ActorRole = actorRole;
            pickContract.ActorUserId = userContext.UserId.Value.ToLower();
        }

        return pickContract;
    }

    bool RequiredPickAfterDecision(TakeDecisionCommand request, ApplicationInboxRequest inbox) =>
        (
            request.Model.Decision == Decision.Approve
            && inbox.EmployeeUserId == userContext.UserId.Value
            && inbox.ManagerLicenceUserId.HasValue()
        )
        || (
            request.Model.Decision == Decision.Approve
            && inbox.EmployeeUserId == userContext.UserId.Value
            && !inbox.ManagerLicenceUserId.HasValue()
            && inbox.GeneralManagerUserId.HasValue()
        )
        || (
            request.Model.Decision == Decision.Approve
            && inbox.ManagerLicenceUserId == userContext.UserId.Value
            && inbox.GeneralManagerUserId.HasValue()
        )
        || (request.Model.Decision == Decision.ReturnToEmployee);
}
