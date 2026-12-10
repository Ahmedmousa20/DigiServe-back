using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Extensions;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;

public class GetAccompanyingCommercialModificationByRequestNumberHandler(
    IMapper mapper,
    IAccompanyingCommercialModificationRepository AccompanyingCommercialModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<AccompanyingCommercial> AccompanyingCommercialRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
)
    : IRequestHandler<
        GetAccompanyingCommercialModificationByRequestNumberQuery,
        AccompanyingCommercialModificationCreateModel
    >
{
    public async Task<AccompanyingCommercialModificationCreateModel> Handle(
        GetAccompanyingCommercialModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercialModification = await AccompanyingCommercialModificationRepository.GetByRequestNumber(
            request.requestNumber
        );

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        AccompanyingCommercial AccompanyingCommercial = (
            await AccompanyingCommercialRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var AccompanyingCommercialModificationModel = mapper.Map<AccompanyingCommercialModificationCreateModel>(
            AccompanyingCommercialModification
        );

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            AccompanyingCommercialModificationModel.AssigneeName = inbox.EmployeeNameEn;
            AccompanyingCommercialModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        AccompanyingCommercialModificationModel.DurationDays =
            AccompanyingCommercialModification.IssueDateGregorian.HasValue()
            && AccompanyingCommercialModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        AccompanyingCommercialModification.DueDateGregorian.Date
                        - AccompanyingCommercialModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == AccompanyingCommercialModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //AccompanyingCommercialModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        AccompanyingCommercialModificationModel.StatusNameAr = inbox.StatusNameAr;

        AccompanyingCommercialModificationModel.StatusNameEn = inbox.StatusNameEn;

        AccompanyingCommercialModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(
            AccompanyingCommercialModification
        );
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // AccompanyingCommercialModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // AccompanyingCommercialModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        AccompanyingCommercialModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            AccompanyingCommercialModification
        );
        AccompanyingCommercialModificationModel.ServiceNameAr = AccompanyingCommercialModification.Service.NameAr;
        AccompanyingCommercialModificationModel.ServiceNameEn = AccompanyingCommercialModification.Service.Name;

        AccompanyingCommercialModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(
            AccompanyingCommercialModification
        );
        AccompanyingCommercialModificationModel.SummitDate = mapper.Map<SummitDateModel>(
            AccompanyingCommercialModification
        );

        AccompanyingCommercialModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            AccompanyingCommercialModification
        );

        AccompanyingCommercialModificationModel.LocalAttendeesNumber = AccompanyingCommercial.LocalAttendeesNumber;
        AccompanyingCommercialModificationModel.InternationalAttendeesNumber =
            AccompanyingCommercial.InternationalAttendeesNumber;
        AccompanyingCommercialModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(AccompanyingCommercial);
        AccompanyingCommercialModificationModel.SummitDetails.CityNameAr = AccompanyingCommercial?.CityObject?.SubLookupAr;
        AccompanyingCommercialModificationModel.SummitDetails.CityNameEn = AccompanyingCommercial?.CityObject?.SubLookupEn;
        AccompanyingCommercialModificationModel.SummitDetails.LocationNameAr = AccompanyingCommercial?.Location?.NameAr;
        AccompanyingCommercialModificationModel.SummitDetails.LocationNameEn = AccompanyingCommercial?.Location?.NameEn;
        AccompanyingCommercialModificationModel.SummitDetails.LocationId = AccompanyingCommercial?.Location?.Id;
        AccompanyingCommercialModificationModel.SummitPlace.BokkEventLocationDocId = AccompanyingCommercialModificationModel?.SummitDetails?.BokkEventLocationDocId;

        return AccompanyingCommercialModificationModel;
    }
}
