using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;

public class GetConsumptiveModificationByRequestNumberHandler(
    IMapper mapper,
    IConsumptiveModificationRepository ConsumptiveModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetConsumptiveModificationByRequestNumberQuery, ConsumptiveModificationCreateModel>
{
    public async Task<ConsumptiveModificationCreateModel> Handle(
        GetConsumptiveModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var ConsumptiveModification = await ConsumptiveModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Consumptive Consumptive = (
            await ConsumptiveRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var ConsumptiveModificationModel = mapper.Map<ConsumptiveModificationCreateModel>(ConsumptiveModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            ConsumptiveModificationModel.AssigneeName = inbox.EmployeeNameEn;
            ConsumptiveModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        ConsumptiveModificationModel.TotalDays = ConsumptiveModification.TotalDays;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == ConsumptiveModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //ConsumptiveModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        ConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;

        ConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;

        ConsumptiveModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(ConsumptiveModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // ConsumptiveModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // ConsumptiveModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        ConsumptiveModificationModel.ConsumptiveModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            ConsumptiveModification
        );
        ConsumptiveModificationModel.ServiceNameAr = ConsumptiveModification.Service.NameAr;
        ConsumptiveModificationModel.ServiceNameEn = ConsumptiveModification.Service.Name;

        ConsumptiveModificationModel.ConsumptivePlace = mapper.Map<ConsumptiveModificationPlaceModel>(
            ConsumptiveModification
        );
        ConsumptiveModificationModel.ConsumptiveDate = mapper.Map<ConsumptiveDateModel>(ConsumptiveModification);

        ConsumptiveModificationModel.ConsumptiveModifyToggle = mapper.Map<ConsumptiveModificationModifiyToggelModel>(
            ConsumptiveModification
        );

        ConsumptiveModificationModel.AttendeesNumber = Consumptive.AttendeesNumber;
        ConsumptiveModificationModel.ConsumptiveDetails = mapper.Map<ConsumptiveDetailsModel>(Consumptive);
        ConsumptiveModificationModel.ConsumptiveDetails.CityNameAr = Consumptive?.CityObject?.SubLookupAr;
        ConsumptiveModificationModel.ConsumptiveDetails.CityNameEn = Consumptive?.CityObject?.SubLookupEn;
        ConsumptiveModificationModel.ConsumptiveDetails.LocationNameAr = Consumptive?.Location?.NameAr;
        ConsumptiveModificationModel.ConsumptiveDetails.LocationNameEn = Consumptive?.Location?.NameEn;
        ConsumptiveModificationModel.ConsumptiveDetails.LocationId = Consumptive?.Location?.Id;
        ConsumptiveModificationModel.ConsumptivePlace.BokkEventLocationDocId = ConsumptiveModificationModel
            ?.ConsumptiveDetails
            ?.BokkEventLocationDocId;

        return ConsumptiveModificationModel;
    }
}
