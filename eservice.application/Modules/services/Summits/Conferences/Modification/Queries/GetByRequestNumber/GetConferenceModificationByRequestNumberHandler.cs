using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Conferences.New;
using core.Extensions;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Conferences.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Conferences.Modification.Queries.GetByRequestNumber;

public class GetConferenceModificationByRequestNumberHandler(
    IMapper mapper,
    IConferenceModificationRepository conferenceModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Conference> conferenceRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetConferenceModificationByRequestNumberQuery, ConferenceModificationCreateModel>
{
    public async Task<ConferenceModificationCreateModel> Handle(
        GetConferenceModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var conferenceModification = await conferenceModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Conference Conference = (
            await conferenceRepository.GetWithIncludesAndConditionAsync(
                c => c.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var ConferenceModificationModel = mapper.Map<ConferenceModificationCreateModel>(conferenceModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            ConferenceModificationModel.AssigneeName = inbox.EmployeeNameEn;
            ConferenceModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        ConferenceModificationModel.DurationDays =
            conferenceModification.IssueDateGregorian.HasValue() && conferenceModification.IssueDateGregorian.HasValue()
                ? (int?)
                    (
                        conferenceModification.DueDateGregorian.Date - conferenceModification.IssueDateGregorian.Date
                    ).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == ConferenceModificationModel.RequestNumber
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        //ConferenceModificationModel.Invoice = latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;
        ConferenceModificationModel.StatusNameAr = inbox.StatusNameAr;

        ConferenceModificationModel.StatusNameEn = inbox.StatusNameEn;

        ConferenceModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(conferenceModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // ConferenceModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // ConferenceModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;
        ConferenceModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(
            conferenceModification
        );
        ConferenceModificationModel.ServiceNameAr = conferenceModification.Service.NameAr;
        ConferenceModificationModel.ServiceNameEn = conferenceModification.Service.Name;

        ConferenceModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(conferenceModification);
        ConferenceModificationModel.SummitDate = mapper.Map<SummitDateModel>(conferenceModification);

        ConferenceModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(
            conferenceModification
        );

        ConferenceModificationModel.LocalAttendeesNumber = Conference.LocalAttendeesNumber;
        ConferenceModificationModel.InternationalAttendeesNumber = Conference.InternationalAttendeesNumber;
        ConferenceModificationModel.SummitDetails = mapper.Map<ConferenceDetailsModel>(Conference);
        ConferenceModificationModel.SummitDetails.CityNameAr = Conference?.CityObject?.SubLookupAr;
        ConferenceModificationModel.SummitDetails.CityNameEn = Conference?.CityObject?.SubLookupEn;
        ConferenceModificationModel.SummitDetails.LocationNameAr = Conference?.Location?.NameAr;
        ConferenceModificationModel.SummitDetails.LocationNameEn = Conference?.Location?.NameEn;
        ConferenceModificationModel.SummitDetails.LocationId = Conference?.Location?.Id;
        ConferenceModificationModel.SummitPlace.BokkEventLocationDocId = ConferenceModificationModel?.SummitDetails?.BokkEventLocationDocId;

        return ConferenceModificationModel;
    }
}
