using AutoMapper;
using core.Entities.Accounts.Speakers;
using core.Entities.Lookup;
using core.Entities.Payments;
using core.Entities.Services;
using core.Entities.Services.Meetings.Lecture.New;
using core.Extensions;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.Lectures.New.ReadModels;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetByRequestNumber;

internal sealed class GetLectureByRequestNumberHandler(
    ILectureRepository LectureRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ExternalSpeaker> externalSpeakerRepo,
    IGenericRepository<Speaker> InternalSpeakerRepo,
    IGenericRepository<LookUp> NationalityRepo,
    IGenericRepository<LookUp> DocumentTypeRepo,
    IUserContext userContext,
    IGenericRepository<LookUp> CountryRepo,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IApplicationRequestSharedService applicationRequestSharedService,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetLectureByRequestNumberQuery, LectureReadModel>
{
    public async Task<LectureReadModel> Handle(
        GetLectureByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var Lecture = await LectureRepository.GetByIdForReviewByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == Lecture.RequestNumber,
            cancellationToken
        );

        var LectureModel = mapper.Map<LectureReadModel>(Lecture);
        LectureModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(Lecture);

        if (Lecture.Halls.Any())
        {
            LectureModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                Lecture.Halls.Select(x => x.Hall)
            );
        }

        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Lecture.RequestNumber,
            cancellationToken
        );

        LectureModel.ApplicationInboxRequest = mapper.Map(applicationInbox, LectureModel.ApplicationInboxRequest);

        // استخدام الـ method الجديدة لجلب بيانات الـ Speaker
        LectureModel.ExternalSpeakerModel = await GetSpeakerAsync(Lecture, cancellationToken);

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == Lecture.RequestNumber)
            .ToListAsync(cancellationToken);

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == Lecture.RequestNumber)
            .ToListAsync(cancellationToken);
        LectureModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        LectureModel.ApplicationNumber = applicationInbox.ApplicationNumber;
        LectureModel.ServiceAttachment = mapper.Map<List<ServiceAttachmentModel>>(serviceAttachments);
        LectureModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);

        // معالجة الـ Status
        var roleNames = userContext.RoleIds.Exist ? userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        var shouldForceUnderProcessing = false;
        if (applicationInbox != null)
        {
            var inboxStatus = (ApplicationRequestStatus)applicationInbox.FKStatusId;

            shouldForceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
                || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;
        }

        if (applicationInbox != null && !isInternalUser && shouldForceUnderProcessing)
        {
            LectureModel.ApplicationInboxRequest.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            LectureModel.ApplicationInboxRequest.StatusNameAr = "قيد الدراسة";
            LectureModel.ApplicationInboxRequest.StatusNameEn = "Under Processing";
        }

        LectureModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);

        var report = await eventReportRepository.GetRequestReport(Lecture.RequestNumber, cancellationToken);
        if (report is not null)
        {
            LectureModel.RelatedRequestsModel.Add(report);
        }
        LectureModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(Lecture);
        LectureModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(Lecture);
        LectureModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(Lecture);
        LectureModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            Lecture
        );

        if (Lecture.LectureMediaCoverageLevels.Any())
        {
            var coverages = Lecture.LectureMediaCoverageLevels.Select(x => x.MediaCoverageLevel);

            LectureModel.MeetingRequestCategoryAndAddressModel.LevelOfMediaCoveragesSepratedByComma = new LookupModel()
            {
                LookupAr = string.Join("+ ", coverages.Select(x => x.LookupAr).Where(s => s.HasValue())),
                LookupEn = string.Join("+ ", coverages.Select(x => x.LookupEn).Where(s => s.HasValue())),
            };
        }

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            Lecture.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        LectureModel.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        LectureModel.Invoice = mapper.Map<InvoiceModel>(invoice);

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            applicationInbox.EntityTypeId,
            (int)applicationInbox.FkLinkedAccountId,
            cancellationToken
        );

        LectureModel.EntityNameAr = entityName.NameAr;
        LectureModel.EntityNameEn = entityName.NameEn;

        return LectureModel;
    }

    private async Task<ExternalSpeakerModel> GetSpeakerAsync(Lecture lecture, CancellationToken ct = default)
    {
        if (lecture == null)
            throw new ArgumentNullException(nameof(lecture));

        var result = new ExternalSpeakerModel
        {
            RequestNumber = lecture.RequestNumber,
            IsExternalSpeaker = !lecture.SpeakerId.HasValue,
        };

        // INTERNAL speaker
        if (lecture.SpeakerId.HasValue)
        {
            var internalSpeaker = (
                await InternalSpeakerRepo.GetWithIncludesAndConditionAsync(
                    x => x.Id == lecture.SpeakerId.Value,
                    x => x.Nationality,
                    x => x.ResidenceCountry
                )
            ).FirstOrDefault();

            result.InternalSpeakerId = internalSpeaker.Id;
            result.FullNameAr = internalSpeaker.FullNameAr;
            result.FullNameEn = internalSpeaker.FullNameEn;
            result.Email = internalSpeaker.Email;
            result.PhoneNumber = internalSpeaker.Phone;
            result.countryCodeNumber = internalSpeaker.CountryCode;
            result.CountryNameAr = internalSpeaker.ResidenceCountry?.LookupAr;
            result.CountryNameEn = internalSpeaker.ResidenceCountry?.LookupEn;
            result.NationalityEn = internalSpeaker.Nationality?.LookupEn;
            result.NationalityAr = internalSpeaker.Nationality?.LookupAr;

            return result;
        }
        else
        {
            // EXTERNAL speaker
            var externalSpeaker = (
                await externalSpeakerRepo.GetWithIncludesAndConditionAsync(
                    x => x.RequestNumber == lecture.RequestNumber,
                    x => x.Nationality,
                    x => x.Country
                )
            ).FirstOrDefault();

            if (externalSpeaker == null)
            {
                return result;
            }

            result.Id = externalSpeaker.Id;
            result.FullNameAr = externalSpeaker.FullNameAr;
            result.FullNameEn = externalSpeaker.FullNameEn;
            result.Email = externalSpeaker.Email;
            result.PhoneNumber = externalSpeaker.PhoneNumber;
            result.FkCountryId = externalSpeaker.FkCountryId;
            result.FkNationalityId = externalSpeaker.FkNationalityId;
            result.FkDocumentTypeId = externalSpeaker.FkDocumentTypeId;
            result.DocumentNumber = externalSpeaker.DocumentNumber;
            result.countryCodeNumber = externalSpeaker.CountryCodeNumber;
            result.CountryNameAr = externalSpeaker.Country?.LookupAr;
            result.CountryNameEn = externalSpeaker.Country?.LookupEn;
            result.NationalityEn = externalSpeaker.Nationality?.LookupEn;
            result.NationalityAr = externalSpeaker.Nationality?.LookupAr;
            //// جلب بيانات الـ Lookups
            //if (externalSpeaker.FkNationalityId.HasValue() && externalSpeaker.FkNationalityId > 0)
            //{
            //    var nationality = await NationalityRepo.FindByConditionAsync(
            //        n => n.Id == externalSpeaker.FkNationalityId,
            //        ct
            //    );
            //    result.NationalityAr = nationality?.LookupAr ?? string.Empty;
            //    result.NationalityEn = nationality?.LookupEn ?? string.Empty;
            //}

            //if (externalSpeaker.FkCountryId.HasValue() && externalSpeaker.FkCountryId > 0)
            //{
            //    var country = await CountryRepo.FindByConditionAsync(c => c.Id == externalSpeaker.FkCountryId, ct);
            //    result.CountryNameEn = country?.LookupEn ?? string.Empty;
            //}

            if (externalSpeaker.FkDocumentTypeId.HasValue() && externalSpeaker.FkDocumentTypeId > 0)
            {
                var documentType = await DocumentTypeRepo.FindByConditionAsync(
                    d => d.Id == externalSpeaker.FkDocumentTypeId,
                    ct
                );
                result.DocumentTypeEn = documentType?.LookupEn ?? string.Empty;
                result.DocumentTypeAr = documentType?.LookupAr ?? string.Empty;
            }

            return result;
        }
    }
}
