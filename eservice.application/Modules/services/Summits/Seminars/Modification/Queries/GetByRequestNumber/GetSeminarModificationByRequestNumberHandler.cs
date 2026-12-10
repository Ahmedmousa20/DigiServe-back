using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Seminars.New;
using core.Extensions;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Seminars.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Seminars.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.Summits.Seminars.Modification.Queries.GetByRequestNumber;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Seminars.Modification.Queries.GetByRequestNumber;

public class GetSeminarModificationByRequestNumberHandler(
    IMapper mapper,
    ISeminarModificationRepository SeminarModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Seminar> SeminarRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetSeminarModificationByRequestNumberQuery, SeminarModificationCreateModel>
{
    public async Task<SeminarModificationCreateModel> Handle(
        GetSeminarModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var SeminarModification = await SeminarModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Seminar Seminar = (
            await SeminarRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var SeminarModificationModel = mapper.Map<SeminarModificationCreateModel>(SeminarModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            SeminarModificationModel.AssigneeName = inbox.EmployeeNameEn;
            SeminarModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        SeminarModificationModel.DurationDays =
            SeminarModification.IssueDateGregorian.HasValue() && SeminarModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (SeminarModification.DueDateGregorian.Date - SeminarModification.IssueDateGregorian.Date).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == SeminarModificationModel.RequestNumber)
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //SeminarModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        SeminarModificationModel.StatusNameAr = inbox.StatusNameAr;

        SeminarModificationModel.StatusNameEn = inbox.StatusNameEn;

        SeminarModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(SeminarModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // SeminarModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // SeminarModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        SeminarModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(SeminarModification);
        SeminarModificationModel.ServiceNameAr = SeminarModification.Service.NameAr;
        SeminarModificationModel.ServiceNameEn = SeminarModification.Service.Name;

        SeminarModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(SeminarModification);
        SeminarModificationModel.SummitDate = mapper.Map<SummitDateModel>(SeminarModification);

        SeminarModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            SeminarModification
        );

        SeminarModificationModel.LocalAttendeesNumber = Seminar.LocalAttendeesNumber;
        SeminarModificationModel.InternationalAttendeesNumber = Seminar.InternationalAttendeesNumber;
        SeminarModificationModel.SummitDetails = mapper.Map<SummitDetailsModel>(Seminar);
        SeminarModificationModel.SummitDetails.CityNameAr = Seminar?.CityObject?.SubLookupAr;
        SeminarModificationModel.SummitDetails.CityNameEn = Seminar?.CityObject?.SubLookupEn;
        SeminarModificationModel.SummitDetails.LocationNameAr = Seminar?.Location?.NameAr;
        SeminarModificationModel.SummitDetails.LocationNameEn = Seminar?.Location?.NameEn;
        SeminarModificationModel.SummitDetails.LocationId = Seminar?.Location?.Id;
        SeminarModificationModel.SummitPlace.BokkEventLocationDocId = SeminarModificationModel?.SummitDetails?.BokkEventLocationDocId;

        return SeminarModificationModel;
    }
}
