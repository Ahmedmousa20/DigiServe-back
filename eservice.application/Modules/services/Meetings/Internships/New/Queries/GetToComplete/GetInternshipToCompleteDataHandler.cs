using AutoMapper;
using core.Entities.Services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetToComplete;

internal sealed class GetInternshipToCompleteDataHandler(
    IInternshipRepository internshipRepository,
    IMapper mapper,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetInternshipToCompleteDataQuery, InternshipRequirementsCompletionModel>
{
    public async Task<InternshipRequirementsCompletionModel> Handle(
        GetInternshipToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var internship = await internshipRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<InternshipRequirementsCompletionModel>(internship);
        model.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataModel>(internship);
        model.MeetingRequestCategoryAndAddressModel = mapper.Map<InternshipRequestCategoryAndAddressModel>(internship);
        model.MeetingRequestCategoryAndAddressModel.MeetingMediaCoverageLevels = internship
            .InternshipMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
            {
                FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
            })
            .ToList();
        model.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceModel>(internship);
        model.MeetingHostPlaceModel.HallIds = internship
            .Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId })
            .ToList();
        model.MeetingHostPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                internship.FKLocationId,
                cancellationToken
            );
        model.MeetingRequestDataModel = mapper.Map<MeetingRequestDataModel>(internship);
        model.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalModel>(internship);
        model.ServiceAttachmentModel.Urls = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        )
            .Select(x => x.AttachmentUrl)
            .ToList();
        model.MeetingRequestDetails = mapper.Map<InternshipDetailsReadModel>(internship);
        model.MeetingDate = mapper.Map<InternshipRequestModificationDateModel>(internship);

        return model;
    }
}
