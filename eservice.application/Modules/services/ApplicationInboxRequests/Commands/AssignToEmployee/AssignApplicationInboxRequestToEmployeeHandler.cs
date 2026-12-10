using AutoMapper;
using Core.Models.Admin.Lookup;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Helpers;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.AssignToEmployee;

internal sealed class AssignApplicationInboxRequestToEmployeeCommandHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserContext userContext,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IMapper mapper,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<AssignApplicationInboxRequestToEmployeeCommand, StatusModel>
{
    public async Task<StatusModel> Handle(
        AssignApplicationInboxRequestToEmployeeCommand request,
        CancellationToken cancellationToken
    )
    {
        var processInstanceId = await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var managerRoles = await userRepository.GetUserWithRolesByIdAsync(userContext.UserId.Value, cancellationToken);
        var userWithRoles = await userRepository.GetUserWithRolesByIdAsync(request.UserId, cancellationToken);
        var userRoleNmas = userWithRoles.Roles.Select(x => x.RoleName);

        var managerRole = managerRoles
            .Roles.Select(x => x.RoleName)
            .Where(r => RoleNames.RoleRank.ContainsKey(r))
            .OrderByDescending(r => RoleNames.RoleRank[r])
            .First();

        var role = userRoleNmas
            .Where(r => RoleNames.RoleRank.ContainsKey(r))
            .OrderByDescending(r => RoleNames.RoleRank[r])
            .First();

        // While the request is with the applicant (returned to complete requirements or to correct
        // the civil defense requirements) Flowable has no user task, so a pick changes nothing and
        // the resubmitted request would go back to whoever returned it. Point the variables Flowable
        // assigns the next review task from at the new assignee instead.
        var isWaitingOnApplicant = !await workflowService.HasActiveTaskAsync(processInstanceId, cancellationToken);

        if (isWaitingOnApplicant)
        {
            await workflowService.UpdateVariableAsync(
                processInstanceId,
                FlowableConstants.Variables.LastAssigneeUserId,
                request.UserId,
                cancellationToken
            );
            await workflowService.UpdateVariableAsync(
                processInstanceId,
                FlowableConstants.Variables.LastAssigneeRole,
                role,
                cancellationToken
            );
            await workflowService.UpdateVariableAsync(
                processInstanceId,
                FlowableConstants.Variables.ReturnAssignee,
                request.UserId,
                cancellationToken
            );
        }
        else
        {
            await workflowService.PickByProcessInstanceIdAsync(
                new()
                {
                    ProcessInstanceId = processInstanceId,
                    Role = role,
                    UserId = request.UserId,
                    RequireLog = false,
                },
                cancellationToken
            );
        }

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );
        var user = await userProfileRepository.LoadUserProfileAsync(request.UserId);
        if (user != null)
        {
            inbox.EmployeeNameAr = user.FullNameAr;
            inbox.EmployeeNameEn = user.FullNameEn;
        }
        inbox.FkCurrentAssigneeUserId = request.UserId;

        // No pick callback comes from Flowable in this case, so fill in what it would have set
        if (isWaitingOnApplicant)
        {
            inbox.FkCurrentAssigneeUserId = request.UserId;
            var profile = userWithRoles.User.Profile;

            if (role == RoleNames.GenManLicName)
            {
                inbox.GeneralManagerUserId = request.UserId;
                inbox.GeneralManagerNameAr = profile.FullNameAr;
                inbox.GeneralManagerNameEn = profile.FullNameEn;
            }
            else if (role == RoleNames.ManLicName)
            {
                inbox.ManagerLicenceUserId = request.UserId;
                inbox.ManagerLicenceNameAr = profile.FullNameAr;
                inbox.ManagerLicenceNameEn = profile.FullNameEn;
            }
            else if (role == RoleNames.EmpLicName)
            {
                inbox.EmployeeUserId = request.UserId;
                inbox.EmployeeNameAr = profile.FullNameAr;
                inbox.EmployeeNameEn = profile.FullNameEn;
            }
        }

        if (role == RoleNames.EmpLicName)
        {
            inbox.ManagerLicenceUserId = null;
            inbox.GeneralManagerUserId = null;
        }
        else if (role == RoleNames.ManLicName)
        {
            inbox.GeneralManagerUserId = null;
        }

        if (isWaitingOnApplicant || role is RoleNames.EmpLicName or RoleNames.ManLicName)
        {
            applicationInboxRequestRepository.Update(inbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);

        #region cron job
        var applicantUserId = await userProfileRepository.GetUserIdByIdAsync(
            inbox.CreationUserId.HasValue ? inbox.CreationUserId.Value : 0,
            cancellationToken
        );
        await RequestAssignedToEmployeeJob.StartTrigger(
            schedulerFactory,
            new()
            {
                ActorUserId = userContext.UserId.Value,
                AssignedUserId = request.UserId,
                RequestNumber = request.RequestNumber,
                Role = managerRole,
                ServiceType = (ServiceType)inbox.FKServiceId,
                ApplicantUserId = applicantUserId,
            }
        );
        #endregion

        return mapper.Map<StatusModel>(status);
    }
}
