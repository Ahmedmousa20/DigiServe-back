using AutoMapper;
using core.Entities.services;
using core.Entities.Services;
using Core.Exceptions;
using core.Models.Services;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using Services.Logging;
using services.Modules.Portal.Events;

namespace services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;

public sealed class CreateServicesCalenderHandler(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IGenericRepository<ServicesCalenderLog> servicesCalenderLogRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : IRequestHandler<CreateServicesCalenderCommand, IEnumerable<ServicesCalenderModel>>
{
    public async Task<IEnumerable<ServicesCalenderModel>> Handle(
        CreateServicesCalenderCommand request,
        CancellationToken cancellationToken
    )
    {
        var model = request.Model;

        if (model is null || model.Docs is null || model.Docs.Count == 0)
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        if (model.Docs.Any(doc => doc is null || string.IsNullOrWhiteSpace(doc.DocId)))
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        // الإقرار إلزامي عند طلب المستخدم الإضافة إلى الروزنامة
        if (request.transferToPortal && !model.CalenderDeclaration)
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        // The request preview tab only knows the request number, so the inbox id
        // is resolved here when the caller did not supply it.
        var fkRequestId = model.FkRequestId ?? await ResolveRequestIdAsync(model.RequestNumber, cancellationToken);

        // A request keeps a single calendar submission; the caller has to delete
        // the stored one before sending a new set of documents.
        if (
            !string.IsNullOrWhiteSpace(model.RequestNumber)
            && (
                await servicesCalenderRepository.FindByConditionAsync(x => x.RequestNumber == model.RequestNumber)
            ).Any()
        )
            throw new BusinessValidationException(ErrorMessages.Conflict);

        var servicesCalenders = model
            .Docs.Select(doc => new ServicesCalender
            {
                FkRequestId = fkRequestId,
                RequestNumber = model.RequestNumber,
                DocId = doc.DocId,
                DocType = doc.DocType,
                CalenderDeclaration = model.CalenderDeclaration,
            })
            .ToList();

        await servicesCalenderRepository.AddRangeAsync(servicesCalenders);

        // The calendar endpoint logs immediately. Calendar documents submitted with the service
        // request are logged when the workflow reaches approval.
        if (request.transferToPortal)
            await LogAddToCalenderAsync(model, fkRequestId, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (request.transferToPortal)
            await PublishToPortalAsync(model, cancellationToken);

        return mapper.Map<IEnumerable<ServicesCalenderModel>>(servicesCalenders);
    }

    /// <summary>
    /// نشر الفعالية على البوابة الإلكترونية - فشل النشر يجب ألا يُفشِل حفظ المستندات
    /// Runs after the rows are committed, because the portal push reads them to transfer the attachments
    /// to the portal file server.
    /// </summary>
    private async Task PublishToPortalAsync(CreateServicesCalenderModel model, CancellationToken cancellationToken)
    {
        try
        {
            var applicationInboxRequest = await FindRequestAsync(model, cancellationToken);

            if (applicationInboxRequest is null)
                return;

            await portalEventService.PublishNewApprovedRequestAsync(applicationInboxRequest, cancellationToken);
        }
        catch (Exception exception)
        {
            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(CreateServicesCalenderHandler)}/{model.RequestNumber}"
            );
        }
    }

    private async Task<ApplicationInboxRequest?> FindRequestAsync(
        CreateServicesCalenderModel model,
        CancellationToken cancellationToken
    )
    {
        if (model.FkRequestId is > 0)
            return await applicationInboxRequestRepository.GetByIdAsync(model.FkRequestId.Value, cancellationToken);

        return string.IsNullOrWhiteSpace(model.RequestNumber)
            ? null
            : await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == model.RequestNumber,
                cancellationToken
            );
    }

    /// <summary>
    /// تسجيل طلب الإضافة إلى الروزنامة مع الإقرارين - يحفظ مع مستندات الروزنامة في نفس العملية
    /// </summary>
    private async Task LogAddToCalenderAsync(
        CreateServicesCalenderModel model,
        int fkRequestId,
        CancellationToken cancellationToken
    )
    {
        // The caller may send only the inbox id; the log keeps the request number too.
        var requestNumber = string.IsNullOrWhiteSpace(model.RequestNumber)
            ? (
                await applicationInboxRequestRepository.GetByIdAsync(fkRequestId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.NotFound)
            ).RequestNumber
            : model.RequestNumber;

        await servicesCalenderLogRepository.AddAsync(
            new ServicesCalenderLog
            {
                FkRequestId = fkRequestId,
                RequestNumber = requestNumber,
                IsAddedToCalender = true,
                CalenderDeclaration = model.CalenderDeclaration,
            },
            cancellationToken
        );
    }

    private async Task<int> ResolveRequestIdAsync(string? requestNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        var inbox =
            (
                await applicationInboxRequestRepository.FindByConditionAsync(x => x.RequestNumber == requestNumber)
            ).FirstOrDefault() ?? throw new NotFoundException(ErrorMessages.NotFound);

        return inbox.Id;
    }
}
