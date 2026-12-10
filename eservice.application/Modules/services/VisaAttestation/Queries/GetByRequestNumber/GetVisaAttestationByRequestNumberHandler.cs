using AutoMapper;
using core.Entities.services;
using core.Entities.Services.VisaAttestationsRequests;
using core.Models.Services.VisaAttestation.ReadModels;
using core.Models.Services.VisaAttestation.WriteModels;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.VisaAttestation.Queries.GetByRequestNumber;

public class GetVisaAttestationByRequestNumberHandler(
    IGenericRepository<VisaAttestationRequest> visaAttestationRepository,
    IMediator mediator,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserProfileRepository userProfileRepository,
    IServiceRepository serviceRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetVisaAttestationByRequestNumberQuery, VisaAttestationReadModel>
{
    public async Task<VisaAttestationReadModel> Handle(
        GetVisaAttestationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.GetByIdAsync(request.FkServiceId, cancellationToken);

        if (!request.IsCreate)
        {
            var visaAttestation = await visaAttestationRepository.FindByConditionAsync(
                x => x.RequestNumber == request.RequestNumber,
                cancellationToken
            );
            var baseRequest = await mediator.Send(
                new GetByRequestNumberAndFKServiceIdQuery(visaAttestation.ParentRequestNumber!, request.FkServiceId),
                cancellationToken
            );

            ApplicationInboxRequest? parentInboxRequest = await GetInboxRequest(visaAttestation.ParentRequestNumber);

            var result = new VisaAttestationReadModel();
            result.BaseRequest = MapBaseRequest(baseRequest, service.NameAr, service.Name);
            result.BaseRequest.ApplicationNumber = parentInboxRequest?.ApplicationNumber;
            result.BaseRequest.UnifiedNumber = await GetEntityUnionNumber(
                parentInboxRequest,
                result.BaseRequest.UnifiedNumber,
                cancellationToken
            );

            result.VisaAttestationRequestApprovalModel = mapper.Map<VisaAttestationRequestApprovalModel>(
                visaAttestation
            );
            result.VisaAttestationModel = mapper.Map<VisaAttestationModel>(visaAttestation);

            return result;
        }
        else
        {
            var baseRequest = await mediator.Send(
                new GetByRequestNumberAndFKServiceIdQuery(request.RequestNumber!, request.FkServiceId),
                cancellationToken
            );

            var result = new VisaAttestationReadModel();

            ApplicationInboxRequest? inboxRequest = await GetInboxRequest(request.RequestNumber);

            result.BaseRequest = MapBaseRequest(baseRequest, service.NameAr, service.Name);
            result.BaseRequest.ApplicationNumber = inboxRequest?.ApplicationNumber;
            result.BaseRequest.UnifiedNumber = await GetEntityUnionNumber(
                inboxRequest,
                result.BaseRequest.UnifiedNumber,
                cancellationToken
            );
            return result;
        }
    }

    private static VisaAttestationBaseRequestReadModel MapBaseRequest(
        object? baseRequest,
        string? serviceNameAr,
        string? serviceNameEn
    )
    {
        var model = new VisaAttestationBaseRequestReadModel
        {
            ServiceTypeAr = serviceNameAr,
            ServiceTypeEn = serviceNameEn ?? string.Empty,
        };

        if (baseRequest is null)
            return model;

        model.RequestNumber = GetPropertyValue<string>(baseRequest, "RequestNumber");
        model.UnifiedNumber = GetPropertyValue<string>(baseRequest, "UnifiedNumber");
        model.NameAr = GetPropertyValue<string>(baseRequest, "NameAr");
        model.NameEn = GetPropertyValue<string>(baseRequest, "NameEn");
        model.IssueDateGregorian = GetPropertyValue<DateTime?>(baseRequest, "IssueDateGregorian");
        model.DueDateGregorian = GetPropertyValue<DateTime?>(baseRequest, "DueDateGregorian");

        return model;
    }

    private static T? GetPropertyValue<T>(object source, string propertyName)
    {
        var property = source.GetType().GetProperty(propertyName);

        if (property is null)
            return default;

        var value = property.GetValue(source);

        if (value is null)
            return default;

        return (T)value;
    }

    private async Task<ApplicationInboxRequest?> GetInboxRequest(string? requestNumber)
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return null;

        return (await applicationInboxRequestRepository.FindByConditionAsync(x => x.RequestNumber == requestNumber))
            .FirstOrDefault();
    }

    /// <summary>
    /// الرقم الموحد يؤخذ من حساب الجهة صاحبة الطلب (شركات / مقر استضافة / جمعية / منظمة خيرية / مركز تدريب)
    /// ويُستخدم الرقم المسجل على الطلب نفسه كبديل عند عدم وجود حساب مرتبط
    /// </summary>
    private async Task<string?> GetEntityUnionNumber(
        ApplicationInboxRequest? inboxRequest,
        string? fallbackUnifiedNumber,
        CancellationToken cancellationToken
    )
    {
        if (inboxRequest?.FkLinkedAccountId is null)
            return fallbackUnifiedNumber;

        (string? LicenseNumber, string? UnionNumber) entityNumbers =
            await applicationRequestSharedService.GetEntityLicenseAndUnionNumberByTypeAsync(
                inboxRequest.EntityTypeId,
                inboxRequest.FkLinkedAccountId.Value,
                cancellationToken
            );

        return entityNumbers.UnionNumber ?? fallbackUnifiedNumber;
    }
}
