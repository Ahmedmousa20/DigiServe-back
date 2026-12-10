using core.Entities.services;
using core.Entities.Services;
using core.Models.Services;
using Infrastructure.Interfaces;
using Services.FileUpload;
using Services.Logging;
using services.Modules.Portal.Events;

namespace services.Modules.services.ServicesCalenders.Shared;

public sealed class ServicesCalenderModificationService(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IUnitOfWork unitOfWork,
    IFileUploadService fileUploadService,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : IServicesCalenderModificationService
{
    public async Task SaveModificationDocsAsync(
        ApplicationInboxRequest modificationInbox,
        bool? addedToElectronicPortalCalendar,
        List<ServicesCalenderDocModel>? docs,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(modificationInbox?.RequestNumber))
            return;

        var storedDocs = await FindDocsAsync(modificationInbox.RequestNumber);

        // Unticking the box drops the calendar submission of the modification altogether.
        var newDocs =
            addedToElectronicPortalCalendar == true && docs is not null
                ? docs.Where(doc => doc is not null && !string.IsNullOrWhiteSpace(doc.DocId))
                    .DistinctBy(doc => doc.DocId)
                    .ToList()
                : new List<ServicesCalenderDocModel>();

        if (storedDocs.Count == 0 && newDocs.Count == 0)
            return;

        servicesCalenderRepository.RemoveRange(storedDocs);
        await servicesCalenderRepository.AddRangeAsync(
            newDocs
                .Select(doc => new ServicesCalender
                {
                    FkRequestId = modificationInbox.Id,
                    RequestNumber = modificationInbox.RequestNumber,
                    DocId = doc.DocId,
                    DocType = doc.DocType,
                })
                .ToList()
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await RemoveFilesAsync(storedDocs, newDocs.Select(doc => doc.DocId));
    }

    public async Task MergeIntoMainRequestAsync(
        string modificationRequestNumber,
        ApplicationInboxRequest mainInbox,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(modificationRequestNumber) || string.IsNullOrWhiteSpace(mainInbox?.RequestNumber))
            return;

        var modificationDocs = await FindDocsAsync(modificationRequestNumber);

        // No calendar docs on the modification: the event keeps the main request's docs, and the portal still gets
        // the approved name/date/place and the "approved modification" status. If the main request was never on
        // the calendar, it has no docs either and the republish does nothing.
        if (modificationDocs.Count == 0)
        {
            await RepublishToPortalAsync(mainInbox, cancellationToken);
            return;
        }

        var mainDocs = await FindDocsAsync(mainInbox.RequestNumber);

        servicesCalenderRepository.RemoveRange(mainDocs);
        await servicesCalenderRepository.AddRangeAsync(
            modificationDocs
                .Select(doc => new ServicesCalender
                {
                    FkRequestId = mainInbox.Id,
                    RequestNumber = mainInbox.RequestNumber,
                    DocId = doc.DocId,
                    DocType = doc.DocType,
                    CalenderDeclaration = doc.CalenderDeclaration,
                })
                .ToList()
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await RemoveFilesAsync(mainDocs, modificationDocs.Select(doc => doc.DocId));
        await RepublishToPortalAsync(mainInbox, cancellationToken);
    }

    private async Task<List<ServicesCalender>> FindDocsAsync(string requestNumber) =>
        (await servicesCalenderRepository.FindByConditionAsync(x => x.RequestNumber == requestNumber)).ToList();

    private async Task RemoveFilesAsync(IEnumerable<ServicesCalender> removedDocs, IEnumerable<string> keptDocIds)
    {
        var keptIds = keptDocIds.ToHashSet();

        foreach (var docId in removedDocs.Select(doc => doc.DocId).Distinct())
        {
            if (string.IsNullOrWhiteSpace(docId) || keptIds.Contains(docId))
                continue;

            try
            {
                await fileUploadService.Remove(docId);
            }
            catch
            {
                // ignored: the row is removed regardless
            }
        }
    }

    private async Task RepublishToPortalAsync(ApplicationInboxRequest mainInbox, CancellationToken cancellationToken)
    {
        try
        {
            await portalEventService.PublishModificationApprovedRequestAsync(mainInbox, cancellationToken);
        }
        catch (Exception exception)
        {
            await PortalEventLog.WriteAsync(
                "MODIFICATION REPUBLISH TO PORTAL FAILED",
                mainInbox.RequestNumber,
                exception.ToString()
            );

            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(ServicesCalenderModificationService)}/{mainInbox.RequestNumber}"
            );
        }
    }
}
