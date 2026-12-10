using core.Entities.services;
using core.Entities.Services;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using Services.FileUpload;
using Services.Logging;
using services.Modules.Portal.Events;

namespace services.Modules.services.ServicesCalenders.Commands.DeleteServicesCalenderByRequestNumber;

public sealed class DeleteServicesCalenderByRequestNumberHandler(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<ServicesCalenderLog> servicesCalenderLogRepository,
    IUnitOfWork unitOfWork,
    IFileUploadService fileUploadService,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : IRequestHandler<DeleteServicesCalenderByRequestNumberCommand, int>
{
    public async Task<int> Handle(
        DeleteServicesCalenderByRequestNumberCommand request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        // Only the user's explicit "remove from calendar" request (the calender endpoint) is logged;
        // the service update flows reuse this command to replace the docs.
        if (request.removeFromPortal)
            await LogRemoveFromCalenderAsync(request.RequestNumber, cancellationToken);

        var servicesCalenders = (
            await servicesCalenderRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        ).ToList();

        if (servicesCalenders.Count == 0)
        {
            if (request.removeFromPortal)
                await unitOfWork.SaveChangesAsync(cancellationToken);

            return 0;
        }

        // Drop the attachments themselves first; a file that fails to delete
        // must not keep the rows alive, so failures are swallowed.
        foreach (var servicesCalender in servicesCalenders)
        {
            if (string.IsNullOrWhiteSpace(servicesCalender.DocId))
                continue;

            try
            {
                await fileUploadService.Remove(servicesCalender.DocId);
            }
            catch
            {
                // ignored: the row is removed regardless
            }
        }

        servicesCalenderRepository.RemoveRange(servicesCalenders);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // حذف الفعالية من البوابة الإلكترونية - فشل الحذف يجب ألا يُفشِل حذف المستندات
        try
        {
            if (request.removeFromPortal)
                await portalEventService.RemoveRequestAsync(request.RequestNumber, cancellationToken);
        }
        catch (Exception exception)
        {
            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(DeleteServicesCalenderByRequestNumberHandler)}/{request.RequestNumber}"
            );
        }

        return servicesCalenders.Count;
    }

    /// <summary>
    /// تسجيل طلب الحذف من الروزنامة (الإقراران false) - يحفظ مع حذف المستندات في نفس العملية
    /// </summary>
    private async Task LogRemoveFromCalenderAsync(string requestNumber, CancellationToken cancellationToken)
    {
        var inbox =
            (
                await applicationInboxRequestRepository.FindByConditionAsync(x => x.RequestNumber == requestNumber)
            ).FirstOrDefault() ?? throw new NotFoundException(ErrorMessages.NotFound);

        await servicesCalenderLogRepository.AddAsync(
            new ServicesCalenderLog
            {
                FkRequestId = inbox.Id,
                RequestNumber = inbox.RequestNumber,
                IsAddedToCalender = false,
                CalenderDeclaration = false,
            },
            cancellationToken
        );
    }
}
