using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Extensions;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;

public class GetAccompanyingConsumptiveModificationByRequestNumberHandler(
    IMapper mapper,
    IAccompanyingConsumptiveModificationRepository AccompanyingConsumptiveModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
)
    : IRequestHandler<
        GetAccompanyingConsumptiveModificationByRequestNumberQuery,
        AccompanyingConsumptiveModificationCreateModel
    >
{
    public async Task<AccompanyingConsumptiveModificationCreateModel> Handle(
        GetAccompanyingConsumptiveModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptiveModification =
            await AccompanyingConsumptiveModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        AccompanyingConsumptive AccompanyingConsumptive = (
            await AccompanyingConsumptiveRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var AccompanyingConsumptiveModificationModel = mapper.Map<AccompanyingConsumptiveModificationCreateModel>(
            AccompanyingConsumptiveModification
        );

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            AccompanyingConsumptiveModificationModel.AssigneeName = inbox.EmployeeNameEn;
            AccompanyingConsumptiveModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        AccompanyingConsumptiveModificationModel.DurationDays =
            AccompanyingConsumptiveModification.IssueDateGregorian.HasValue()
            && AccompanyingConsumptiveModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        AccompanyingConsumptiveModification.DueDateGregorian.Date
                        - AccompanyingConsumptiveModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == AccompanyingConsumptiveModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //AccompanyingConsumptiveModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        AccompanyingConsumptiveModificationModel.StatusNameAr = inbox.StatusNameAr;

        AccompanyingConsumptiveModificationModel.StatusNameEn = inbox.StatusNameEn;

        AccompanyingConsumptiveModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(
            AccompanyingConsumptiveModification
        );
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // AccompanyingConsumptiveModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // AccompanyingConsumptiveModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        AccompanyingConsumptiveModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            AccompanyingConsumptiveModification
        );
        AccompanyingConsumptiveModificationModel.ServiceNameAr = AccompanyingConsumptiveModification.Service.NameAr;
        AccompanyingConsumptiveModificationModel.ServiceNameEn = AccompanyingConsumptiveModification.Service.Name;

        AccompanyingConsumptiveModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(
            AccompanyingConsumptiveModification
        );
        AccompanyingConsumptiveModificationModel.SummitDate = mapper.Map<SummitDateModel>(
            AccompanyingConsumptiveModification
        );

        AccompanyingConsumptiveModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            AccompanyingConsumptiveModification
        );

        AccompanyingConsumptiveModificationModel.LocalAttendeesNumber = AccompanyingConsumptive.LocalAttendeesNumber;
        AccompanyingConsumptiveModificationModel.InternationalAttendeesNumber =
            AccompanyingConsumptive.InternationalAttendeesNumber;
        AccompanyingConsumptiveModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(
            AccompanyingConsumptive
        );
        AccompanyingConsumptiveModificationModel.SummitDetails.CityNameAr = AccompanyingConsumptive?.CityObject?.SubLookupAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.CityNameEn = AccompanyingConsumptive?.CityObject?.SubLookupEn;
        AccompanyingConsumptiveModificationModel.SummitDetails.LocationNameAr = AccompanyingConsumptive?.Location?.NameAr;
        AccompanyingConsumptiveModificationModel.SummitDetails.LocationNameEn = AccompanyingConsumptive?.Location?.NameEn;
        AccompanyingConsumptiveModificationModel.SummitDetails.LocationId = AccompanyingConsumptive?.Location?.Id;
        AccompanyingConsumptiveModificationModel.SummitPlace.BokkEventLocationDocId = AccompanyingConsumptiveModificationModel?.SummitDetails?.BokkEventLocationDocId;

        return AccompanyingConsumptiveModificationModel;
    }
}
