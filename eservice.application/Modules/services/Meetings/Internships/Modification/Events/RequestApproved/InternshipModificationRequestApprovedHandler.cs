using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Templates.License;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Internships.Modification.Events.RequestApproved;

internal sealed class InternshipModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IInternshipModificationRepository internshipModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    ILicenseService licenseService
) : INotificationHandler<InternshipModificationRequestApprovedEvent>
{
    public async Task Handle(
        InternshipModificationRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var internshipModification = await internshipModificationRepository.GetByRequestNumberForMergeChangesAsync(
            notification.RequestNumber,
            cancellationToken
        );

        var internshipmodificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == internshipModification.Internship.RequestNumber,
            cancellationToken
        );

        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);
        internshipModification.Internship.MergeNameChanges(internshipModification);
        mainInbox.MergeNameChanges(internshipModification.NameAr, internshipModification.NameEn, mainInbox.ShortName);
        if (internshipModification.IsPlaceChanged)
        {
            internshipModification.Internship.MergePlaceChanges(internshipModification);
            mainInbox.MergePlaceChanges(
                internshipModification.City,
                internshipModification.Location,
                internshipModification.Region
            );
        }

        if (internshipModification.IsDateChanged)
        {
            internshipModification.Internship.MergeDateChanges(internshipModification);
            mainInbox.MergeDateChanges(
                internshipModification.IssueDateGregorian.Value,
                internshipModification.DueDateGregorian.Value,
                internshipModification.IssueAppointment.Value,
                internshipModification.DueAppointment.Value,
                internshipModification.IssueDateHijri,
                internshipModification.DueDateHijri
            );
        }
        var todaySaudiDate = GlobalFunction.GetSaudiDateToday();
        var licenseFileIdAr = await licenseService.GenerateAsync(
            (ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate,
            TemplateLanguage.Ar
        );
        var licenseFileIdEn = await licenseService.GenerateAsync(
            (ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate,
            TemplateLanguage.En
        );

        var model = new InternshipModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Internship,
            FkStatusId = internshipmodificationInbox.FKStatusId,
            RequestNumber = internshipmodificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.InternshipModificationRequestApprovedEvent,
            RequestNumber = internshipmodificationInbox.RequestNumber,
            FkApplicantUserId = notification.ApplicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId.ToLower(),
            FkStatusId = internshipmodificationInbox.FKStatusId,
            ApplicationNumber = internshipmodificationInbox.ApplicationNumber,
            CreationUserRole = notification.Role,
            FKServiceId = internshipmodificationInbox.FKServiceId,
            FkProcessId = internshipmodificationInbox.ProcessId,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
            LicenseDocId = licenseFileIdAr,
            LicenseDocIdEn = licenseFileIdEn,
        };

        if (licenseFileIdAr is not null && licenseFileIdEn is not null)
        {
            mainInbox.LicenseDocId = licenseFileIdAr;
            mainInbox.LicenseDocIdEn = licenseFileIdEn;
            mainInbox.LicenseIssueDate = todaySaudiDate;
            applicationInboxRequestRepository.Update(mainInbox);
        }
        internshipModificationRepository.Update(internshipModification);
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
