using AutoMapper;
using core.Entities.services;
using Core.Models.Admin.Lookup;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Commands.Pick;

namespace services.Modules.services.ApplicationInboxRequests.Commands.Select;

internal sealed class PickApplicationInboxRequestHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserContext userContext,
    IRoleRepository roleRepository,
    IStatusRepository statusRepository,
    IMapper mapper,
    IWorkflowService workflowService,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<PickApplicationInboxRequestCommand, StatusModel>
{
    public async Task<StatusModel> Handle(
        PickApplicationInboxRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        var processInstanceId = await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var role = userContext
            .RoleNames.Value.Where(r => RoleNames.RoleRank.ContainsKey(r))
            .OrderByDescending(r => RoleNames.RoleRank[r])
            .First();

        await workflowService.PickByProcessInstanceIdAsync(
            new PickRequestContract()
            {
                ProcessInstanceId = processInstanceId,
                Role = role,
                UserId = userContext.UserId.Value,
                RequireLog = true,
            },
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );
        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        return mapper.Map<StatusModel>(status);
    }

    async Task<ApplicationInboxRequest> HandleApplicationInboxStatusAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        var userWithRoles = await userRepository.GetUserWithRolesByIdAsync(userContext.UserId.Value, cancellationToken);
        var userRoleNmas = userWithRoles.Roles.Select(x => x.RoleName);

        if (userRoleNmas.Contains(RoleNames.GenManLic))
        {
            inbox.GeneralManagerUserId = userContext.UserId.Value;
            inbox.GeneralManagerNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.GeneralManagerNameEn = userWithRoles.User.Profile.FullNameEn;
            applicationInboxRequestRepository.Update(inbox);
            return inbox;
        }

        if (userRoleNmas.Contains(RoleNames.ManLic))
        {
            inbox.ManagerLicenceUserId = userContext.UserId.Value;
            inbox.ManagerLicenceNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.ManagerLicenceNameEn = userWithRoles.User.Profile.FullNameEn;
            applicationInboxRequestRepository.Update(inbox);
            return inbox;
        }

        if (userRoleNmas.Contains(RoleNames.EmpLic))
        {
            inbox.EmployeeUserId = userContext.UserId.Value;
            inbox.EmployeeNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.EmployeeNameEn = userWithRoles.User.Profile.FullNameEn;
            applicationInboxRequestRepository.Update(inbox);
            return inbox;
        }

        return inbox;
    }
}
