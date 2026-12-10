using core.Entities.Services;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Templates.License;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Lectures.Modification.Events.RequestApproved;

internal sealed class LectureModificationRequestApprovedHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    ILectureModificationRepository LectureModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    ILookupRepository lookupRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IRoleRepository roleRepository,
    ILicenseService licenseService
) : INotificationHandler<LectureModificationRequestApprovedEvent>
{
    public async Task Handle(LectureModificationRequestApprovedEvent notification, CancellationToken cancellationToken)
    {
        var lectureModification = await LectureModificationRepository.GetByRequestNumberForMergeChangesAsync(
            notification.RequestNumber,
            cancellationToken
        );

        var modificationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == lectureModification.Lecture.RequestNumber,
            cancellationToken
        );

        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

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

        lectureModification.Lecture.MergeNameChanges(lectureModification);
        mainInbox.MergeNameChanges(
            lectureModification.NameAr,
            lectureModification.NameEn,
            lectureModification.ShortName
        );

        if (lectureModification.IsPlaceChanged)
        {
            lectureModification.Lecture.MergePlaceChanges(lectureModification);
            mainInbox.MergePlaceChanges(
                lectureModification.City,
                lectureModification.Location,
                lectureModification.Region
            );
        }

        if (lectureModification.IsDateChanged)
        {
            lectureModification.Lecture.MergeDateChanges(lectureModification);
            mainInbox.MergeDateChanges(
                lectureModification.IssueDateGregorian.Value,
                null,
                lectureModification.IssueAppointment.Value,
                lectureModification.DueAppointment.Value,
                lectureModification.IssueDateHijri,
                null
            );
        }

        var model = new LectureModificationRequestApprovedModel()
        {
            FkServiceId = (int)ServiceType.Lecture,
            FkStatusId = modificationInbox.FKStatusId,
            RequestNumber = modificationInbox.RequestNumber,
        };
        var log = new RequestActionLog
        {
            JsonValue = model.SerializeObject(),
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
            FkEventTypeId = (int)ApplicationInboxEventType.LectureModificationRequestApprovedEvent,
            RequestNumber = modificationInbox.RequestNumber,
            FkApplicantUserId = notification.ApplicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId.ToLower(),
            FkStatusId = modificationInbox.FKStatusId,
            ApplicationNumber = modificationInbox.ApplicationNumber,
            CreationUserRole = notification.Role,
            FKServiceId = modificationInbox.FKServiceId,
            FkProcessId = modificationInbox.ProcessId,
            RoleNameEn = role.RoleName,
            RoleNameAr = role.RoleNameAr,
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
        LectureModificationRepository.Update(lectureModification);
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
