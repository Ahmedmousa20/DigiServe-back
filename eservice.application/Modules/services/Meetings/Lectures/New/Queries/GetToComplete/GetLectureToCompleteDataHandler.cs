using AutoMapper;
using core.Entities.Accounts.Speakers;
using core.Entities.Services;
using core.Entities.Services.Meetings.Lecture.New;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.Services.Meetings.New.ReadModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Accounts.ExternalSpeakers;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetToComplete;

internal sealed class GetLectureToCompleteDataHandler(
    ILectureRepository LectureRepository,
    IMapper mapper,
    IGenericRepository<Speaker> speakerRepository,
    IExternalSpeakerRepository externalSpeakerRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetLectureToCompleteDataQuery, LectureRequirementsCompletionModel>
{
    public async Task<LectureRequirementsCompletionModel> Handle(
        GetLectureToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var Lecture = await LectureRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<LectureRequirementsCompletionModel>(Lecture);
        model.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataModel>(Lecture);
        model.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressModel>(Lecture);

        var speaker = await GetSpeakerAsync(Lecture, cancellationToken);
        model.MeetingHostExternalSpeakerModel = speaker;

        model.MeetingRequestCategoryAndAddressModel.MeetingMediaCoverageLevels = Lecture
            .LectureMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
            {
                FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
            })
            .ToList();
        model.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceModel>(Lecture);
        model.MeetingHostPlaceModel.HallIds = Lecture
            .Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId })
            .ToList();
        model.MeetingHostPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                Lecture.FKLocationId,
                cancellationToken
            );

        model.MeetingRequestDataModel = mapper.Map<MeetingRequestDataModel>(Lecture);

        model.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalModel>(Lecture);
        model.ServiceAttachmentModel.Urls = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        )
            .Select(x => x.AttachmentUrl)
            .ToList();
        model.MeetingRequestDetails = mapper.Map<MeetingRequestDetailsReadModel>(Lecture);

        model.MeetingDate = mapper.Map<MeetingRequestModificationDateModel>(Lecture);
        return model;
    }

    private async Task<ExternalSpeakerModel> GetSpeakerAsync(Lecture lecture, CancellationToken ct = default)
    {
        if (lecture == null)
            throw new ArgumentNullException(nameof(lecture));

        // Prepare a "base" model with lecture context
        var result = new ExternalSpeakerModel
        {
            RequestNumber = lecture.RequestNumber,
            LectureId = lecture.Id, // assuming Lecture has Id
            IsExternalSpeaker = !lecture.SpeakerId.HasValue,
        };

        // INTERNAL speaker
        if (lecture.SpeakerId.HasValue)
        {
            var internalSpeaker = await speakerRepository.GetByFilterAsync(x => x.Id == lecture.SpeakerId.Value);

            if (internalSpeaker is null)
                return result;

            result.InternalSpeakerId = internalSpeaker.Id;
            result.FullNameAr = internalSpeaker.FullNameAr;
            result.FullNameEn = internalSpeaker.FullNameEn;
            result.Email = internalSpeaker.Email;
            result.PhoneNumber = internalSpeaker.Phone;

            // Your internal entity doesn't have FK IDs for country/nationality/doc type,
            // so map what you can:
            result.countryCodeNumber = internalSpeaker.CountryCode;

            // If you *must* fill NationalityName/CountryName, you need lookup joins
            // or additional repositories. Otherwise leave null.
            return result;
        }
        else
        {
            // EXTERNAL speaker
            var externalSpeaker = await externalSpeakerRepository.GetByRequestNumberAsync(lecture.RequestNumber, ct);

            // Older requests can have no speaker record. Keep the original request
            // available for date/place modifications, as the review query does.
            if (externalSpeaker is null)
                return result;

            // Map fields from ExternalSpeaker -> ExternalSpeakerModel
            // Adjust property names based on your ExternalSpeaker entity
            result.Id = externalSpeaker.Id;
            result.FullNameAr = externalSpeaker.FullNameAr;
            result.FullNameEn = externalSpeaker.FullNameEn; // or FullNameEn if exists in entity
            result.Email = externalSpeaker.Email;
            result.PhoneNumber = externalSpeaker.PhoneNumber;
            result.NationalityAr = externalSpeaker.Nationality?.LookupAr;
            result.NationalityEn = externalSpeaker.Nationality?.LookupEn;
            result.FkCountryId = externalSpeaker.FkCountryId; // adjust naming
            result.FkNationalityId = externalSpeaker.FkNationalityId;
            result.FkDocumentTypeId = externalSpeaker.FkDocumentTypeId;
            result.DocumentNumber = externalSpeaker.DocumentNumber;
            var DocumentType = await lookupRepository.FindByConditionAsync(x =>
                x.Id == externalSpeaker.FkDocumentTypeId
            );

            result.DocumentTypeAr = DocumentType.Select(x => x.LookupAr).FirstOrDefault();

            var nationalityLookup = await lookupRepository.FindByConditionAsync(x =>
                x.Id == externalSpeaker.FkNationalityId
            );

            result.Nationality = nationalityLookup.Select(x => x.LookupEn).FirstOrDefault();

            var countryLookup = await lookupRepository.FindByConditionAsync(
                x => x.Id == externalSpeaker.FkCountryId,
                ct
            );

            result.CountryNameEn = countryLookup?.LookupEn;
            result.CountryNameAr = countryLookup?.LookupAr;
            result.CountryName = countryLookup?.LookupAr;

            // If entity has these:
            result.countryCodeNumber = externalSpeaker.CountryCodeNumber; // or CountryCode

            return result;
        }
    }
}
