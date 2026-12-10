using AutoMapper;
using core.Entities.Payments;
using core.Entities.Services;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.services.Meetings.Workshops.New.ReadModels;
using core.Models.Services;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetById;

internal sealed class GetWorkshopByIdHandler(
    IWorkshopRepository workshopRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetWorkshopByIdQuery, WorkshopReadModel>
{
    public async Task<WorkshopReadModel> Handle(GetWorkshopByIdQuery request, CancellationToken cancellationToken)
    {
        var workshop = await workshopRepository.GetByIdForReviewByIdAsync(request.Id, cancellationToken);
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == workshop.RequestNumber,
            cancellationToken
        );

        var workshopModel = mapper.Map<WorkshopReadModel>(workshop);
        workshopModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(workshop);

        if (workshop.Halls.Any())
        {
            workshopModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                workshop.Halls.Select(x => x.Hall)
            );
        }
        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == workshop.RequestNumber,
            cancellationToken
        );

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == workshop.RequestNumber)
            .ToListAsync();

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == workshop.RequestNumber)
            .ToListAsync(cancellationToken);

        workshopModel.ServiceAttachment = mapper.Map<List<ServiceAttachmentModel>>(serviceAttachments);

        workshopModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        workshopModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);
        workshopModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(workshop);
        workshopModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(workshop);
        workshopModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(workshop);
        workshopModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            workshop
        );
        workshopModel.Invoice = mapper.Map<InvoiceModel>(invoice);

        var report = await eventReportRepository.GetRequestReport(workshop.RequestNumber, cancellationToken);
        if (report is not null)
        {
            workshopModel.RelatedRequestsModel.Add(report);
        }

        return workshopModel;
    }
}
