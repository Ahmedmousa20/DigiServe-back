using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Extensions;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.Exhbition.Informatives.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Informatives.Modification.Queries.GetByRequestNumber;

public class GetInformativeModificationByRequestNumberHandler(
    IMapper mapper,
    IInformativeModificationRepository InformativeModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Informative> InformativeRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetInformativeModificationByRequestNumberQuery, InformativeModificationReadModel>
{
    public async Task<InformativeModificationReadModel> Handle(
        GetInformativeModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var InformativeModification = await InformativeModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Informative Informative = (
            await InformativeRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var InformativeModificationModel = mapper.Map<InformativeModificationReadModel>(InformativeModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            InformativeModificationModel.AssigneeName = inbox.EmployeeNameEn;
            InformativeModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        InformativeModificationModel.DurationDays =
            InformativeModification.IssueDateGregorian.HasValue()
            && InformativeModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        InformativeModification.DueDateGregorian.Date - InformativeModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == InformativeModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //InformativeModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        InformativeModificationModel.StatusNameAr = inbox.StatusNameAr;

        InformativeModificationModel.StatusNameEn = inbox.StatusNameEn;

        InformativeModificationModel.Declaration = mapper.Map<ExhibitionDeclarationModel>(InformativeModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // InformativeModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // InformativeModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        InformativeModificationModel.InformativeModifyReason = mapper.Map<ExhibitionReasonModificationModel>(
            InformativeModification
        );
        InformativeModificationModel.ServiceNameAr = InformativeModification.Service.NameAr;
        InformativeModificationModel.ServiceNameEn = InformativeModification.Service.Name;

        InformativeModificationModel.InformativePlace = mapper.Map<InformativeModificationPlaceModel>(
            InformativeModification
        );
        InformativeModificationModel.InformativeDate = mapper.Map<InformativeDateModel>(InformativeModification);

        InformativeModificationModel.InformativeModifyToggle = mapper.Map<InformativeModificationModifiyToggelModel>(
            InformativeModification
        );

        InformativeModificationModel.LocalAttendeesNumber = Informative.LocalAttendeesNumber;
        InformativeModificationModel.InternationalAttendeesNumber = Informative.InternationalAttendeesNumber;
        InformativeModificationModel.InformativeDetails = mapper.Map<InformativeDetailsModel>(Informative);
        InformativeModificationModel.InformativeDetails.CityNameAr = Informative?.CityObject?.SubLookupAr;
        InformativeModificationModel.InformativeDetails.CityNameEn = Informative?.CityObject?.SubLookupEn;
        InformativeModificationModel.InformativeDetails.LocationNameAr = Informative?.Location?.NameAr;
        InformativeModificationModel.InformativeDetails.LocationNameEn = Informative?.Location?.NameEn;
        InformativeModificationModel.InformativeDetails.LocationId = Informative?.Location?.Id;
        InformativeModificationModel.InformativePlace.FKLocationId = Informative?.Location?.Id;
        InformativeModificationModel.InformativePlace.BokkEventLocationDocId = InformativeModificationModel?.InformativeDetails?.BokkEventLocationDocId;
        return InformativeModificationModel;
    }
}
