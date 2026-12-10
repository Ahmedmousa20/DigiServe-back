using AutoMapper;
using core.Entities.Payments;
using core.Entities.Services;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services;
using core.Models.Services.Meetings.Internships.New.ReadModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetById;

internal sealed class GetInternshipByIdHandler(
    IInternshipRepository internshipRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IEventReportRepository eventReportRepository
) : IRequestHandler<GetInternshipByIdQuery, InternshipReadModel>
{
    public async Task<InternshipReadModel> Handle(GetInternshipByIdQuery request, CancellationToken cancellationToken)
    {
        var internship = await internshipRepository.GetByIdForReviewByIdAsync(request.Id, cancellationToken);
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == internship.RequestNumber,
            cancellationToken
        );

        var internshipModel = mapper.Map<InternshipReadModel>(internship);
        internshipModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(internship);

        if (internship.Halls.Any())
        {
            internshipModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                internship.Halls.Select(x => x.Hall)
            );
        }
        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == internship.RequestNumber,
            cancellationToken
        );

        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == internship.RequestNumber)
            .ToListAsync();

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == internship.RequestNumber)
            .ToListAsync(cancellationToken);

        internshipModel.ServiceAttachments = new ServiceAttachmentModel()
        {
            Urls = serviceAttachments.Select(x => x.AttachmentUrl).ToList(),
        };
        internshipModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        internshipModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);
        internshipModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(internship);
        internshipModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(internship);
        internshipModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(internship);
        internshipModel.InternshipCategoryAndAddressModel = mapper.Map<InternshipCategoryAndAddressReadModel>(
            internship
        );
        internshipModel.Invoice = mapper.Map<InvoiceModel>(invoice);
        var report = await eventReportRepository.GetRequestReport(internship.RequestNumber, cancellationToken);
        if (report is not null)
        {
            internshipModel.RelatedRequestsModel.Add(report);
        }
        return internshipModel;
    }
}
