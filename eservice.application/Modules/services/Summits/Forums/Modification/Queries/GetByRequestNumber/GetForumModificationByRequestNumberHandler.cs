using AutoMapper;
using core.Entities.Payments;
using core.Entities.services;
using core.Entities.Services.Summit.Forums.New;
using core.Extensions;
using core.Models.Services.Summit.Forums.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Forums.Modification;
using Infrastructure.Interfaces;
using MediatR;
using services.Extensions;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Forums.Modification.Queries.GetByRequestNumber;

public class GetForumModificationByRequestNumberHandler(
    IMapper mapper,
    IForumModificationRepository forumModificationRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<Forum> forumRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IServicesCalenderReader servicesCalenderReader
) : IRequestHandler<GetForumModificationByRequestNumberQuery, ForumModificationCreateModel>
{
    public async Task<ForumModificationCreateModel> Handle(
        GetForumModificationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var forumModification = await forumModificationRepository.GetByRequestNumber(request.requestNumber);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        Forum forum = (
            await forumRepository.GetWithIncludesAndConditionAsync(
                f => f.RequestNumber == inbox.ParentRequestNumber,
                cancellationToken,
                i => i.CityObject,
                i => i.Location
            )
        ).FirstOrDefault();

        var forumModificationModel = mapper.Map<ForumModificationCreateModel>(forumModification);

        if (inbox != null && !string.IsNullOrEmpty(inbox.EmployeeNameEn) && !string.IsNullOrEmpty(inbox.EmployeeNameAr))
        {
            forumModificationModel.AssigneeName = inbox.EmployeeNameEn;
            forumModificationModel.AssigneeNameAr = inbox.EmployeeNameAr;
        }

        forumModificationModel.DurationDays =
            forumModification.IssueDateGregorian.HasValue() && forumModification.IssueDateGregorian.HasValue()
                ? (int?)(forumModification.DueDateGregorian.Date - forumModification.IssueDateGregorian.Date).TotalDays
                : null;

        var latestInvoice = (
            await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == forumModificationModel.RequestNumber)
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        // If your DTO has a place for invoice fields, map/assign here
        // forumModificationModel.Invoice =
        //     latestInvoice != null ? mapper.Map<InvoiceModel>(latestInvoice) : null;

        forumModificationModel.StatusNameAr = inbox.StatusNameAr;
        forumModificationModel.StatusNameEn = inbox.StatusNameEn;

        forumModificationModel.Declaration = mapper.Map<SummitDeclarationModel>(forumModification);
        // The portal calendar is switched off for modification requests.
        // var calenderDocs = await servicesCalenderReader.GetDocsAsync(request.requestNumber, cancellationToken);
        // forumModificationModel.Declaration.AddedToElectronicPortalCalendar = calenderDocs.Count > 0;
        // forumModificationModel.Declaration.CalenderDocs = calenderDocs.Count == 0 ? null : calenderDocs;

        forumModificationModel.SummitModifyReason = mapper.Map<SummitReasonModificationModel>(forumModification);

        forumModificationModel.ServiceNameAr = forumModification.Service.NameAr;
        forumModificationModel.ServiceNameEn = forumModification.Service.Name;

        forumModificationModel.SummitPlace = mapper.Map<SummitModificationPlaceModel>(forumModification);

        forumModificationModel.SummitDate = mapper.Map<SummitDateModel>(forumModification);

        forumModificationModel.SummitModifyToggle = mapper.Map<SummitModificationModifiyToggelModel>(forumModification);

        forumModificationModel.LocalAttendeesNumber = forum.LocalAttendeesNumber;

        forumModificationModel.InternationalAttendeesNumber = forum.InternationalAttendeesNumber;

        forumModificationModel.SummitDetails = mapper.Map<ForumDetailsModel>(forum);

        forumModificationModel.SummitDetails.CityNameAr = forum?.CityObject?.SubLookupAr;

        forumModificationModel.SummitDetails.CityNameEn = forum?.CityObject?.SubLookupEn;

        forumModificationModel.SummitDetails.LocationNameAr = forum?.Location?.NameAr;

        forumModificationModel.SummitDetails.LocationNameEn = forum?.Location?.NameEn;
        forumModificationModel.SummitDetails.LocationId = forum?.Location?.Id;
        forumModificationModel.SummitPlace.BokkEventLocationDocId = forumModificationModel?.SummitDetails?.BokkEventLocationDocId;

        return forumModificationModel;
    }
}
