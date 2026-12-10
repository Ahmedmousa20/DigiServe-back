using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Payments;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.services.Meetings.New.ReadModels;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Meetings.Gatherings.New.Queries.GetById;

namespace services.Modules.services.Meetings.gathering.New.Queries.GetById;

internal sealed class GetGatheringByIdHandler(
    IGatheringRepository gatheringRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper
) : IRequestHandler<GetGatheringByIdQuery, GatheringReadModel>
{
    public async Task<GatheringReadModel> Handle(GetGatheringByIdQuery request, CancellationToken cancellationToken)
    {
        var workshop = await gatheringRepository.GetByIdForReviewAsync(request.Id, cancellationToken);
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == workshop.RequestNumber,
            cancellationToken
        );

        var workshopModel = mapper.Map<GatheringReadModel>(workshop);
        workshopModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(workshop);

        if (workshop.Halls.Any())
        {
            workshopModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                workshop.Halls.Select(x => x.Hall)
            );
        }
        workshopModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(workshop);
        workshopModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(workshop);
        workshopModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(workshop);
        workshopModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            workshop
        );
        workshopModel.Invoice = mapper.Map<InvoiceModel>(invoice);
        return workshopModel;
    }
}
