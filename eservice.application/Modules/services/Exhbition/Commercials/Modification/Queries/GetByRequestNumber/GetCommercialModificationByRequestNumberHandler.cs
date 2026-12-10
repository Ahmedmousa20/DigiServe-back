using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Extensions;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.Exhbition.Commercials.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Commercials.Modification.Queries.GetByRequestNumber;

public class GetCommercialModificationByRequestNumberHandler(
    IMapper mapper,
    ICommercialModificationRepository commercialModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Commercial> commercialRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetCommercialModificationByRequestNumberQuery, CommercialModificationReadModel>
{
    public async Task<CommercialModificationReadModel> Handle(
        GetCommercialModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var CommercialModification = await commercialModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Commercial commercial = (
            await commercialRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var CommercialModificationModel = mapper.Map<CommercialModificationReadModel>(CommercialModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            CommercialModificationModel.AssigneeName = inbox.EmployeeNameEn;
            CommercialModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        CommercialModificationModel.DurationDays =
            CommercialModification.IssueDateGregorian.HasValue() && CommercialModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        CommercialModification.DueDateGregorian.Date - CommercialModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == CommercialModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //CommercialModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        CommercialModificationModel.StatusNameAr = inbox.StatusNameAr;

        CommercialModificationModel.StatusNameEn = inbox.StatusNameEn;

        CommercialModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(CommercialModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // CommercialModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // CommercialModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        CommercialModificationModel.CommercialModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            CommercialModification
        );
        CommercialModificationModel.ServiceNameAr = CommercialModification.Service.NameAr;
        CommercialModificationModel.ServiceNameEn = CommercialModification.Service.Name;

        CommercialModificationModel.CommercialPlace = mapper.Map<CommercialModificationPlaceModel>(
            CommercialModification
        );
        CommercialModificationModel.CommercialDate = mapper.Map<CommercialDateModel>(CommercialModification);

        CommercialModificationModel.CommercialModifyToggle = mapper.Map<CommercialModificationModifiyToggelModel>(
            CommercialModification
        );

        CommercialModificationModel.LocalAttendeesNumber = commercial.LocalAttendeesNumber;
        CommercialModificationModel.InternationalAttendeesNumber = commercial.InternationalAttendeesNumber;
        CommercialModificationModel.CommercialDetails = mapper.Map<CommercialDetailsModel>(commercial);
        CommercialModificationModel.CommercialDetails.CityNameAr = commercial?.CityObject?.SubLookupAr;
        CommercialModificationModel.CommercialDetails.CityNameEn = commercial?.CityObject?.SubLookupEn;
        CommercialModificationModel.CommercialDetails.LocationNameAr = commercial?.Location?.NameAr;
        CommercialModificationModel.CommercialDetails.LocationNameEn = commercial?.Location?.NameEn;
        CommercialModificationModel.CommercialDetails.LocationId = commercial?.Location?.Id;
        CommercialModificationModel.CommercialPlace.BokkEventLocationDocId = CommercialModificationModel?.CommercialDetails?.BokkEventLocationDocId;

        return CommercialModificationModel;
    }
}
