using core.Models.services;
using Core.SharedModels.Response;
using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;

public class GetApplicantInboxWithStatusHandler(
    IApplicationInboxRequestRepository _repo,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetApplicantInboxWithStatusQuery, PaginatedResult<ApplicantInboxRequestModel>>
{
    public async Task<PaginatedResult<ApplicantInboxRequestModel>> Handle(
        GetApplicantInboxWithStatusQuery request,
        CancellationToken cancellationToken
    )
    {
        var result = await _repo.GetApplicantInboxWithStatusAsync(
            request.ProfileId,
            request.Filter,
            request.Paging,
            cancellationToken
        );

        // نفس الطلب قد يتكرر بنفس الجهة، فنخزن بيانات الجهة مؤقتًا لتجنب تكرار الاستعلام
        var entityNames = new Dictionary<(int EntityTypeId, int LinkedAccountId), (string? NameAr, string? NameEn)>();
        var entityNumbers =
            new Dictionary<(int EntityTypeId, int LinkedAccountId), (string? LicenseNumber, string? UnionNumber)>();

        foreach (var inbox in result.List)
        {
            if (inbox.FkLinkedAccountId is null)
                continue;

            var key = (inbox.EntityTypeId, inbox.FkLinkedAccountId.Value);

            if (!entityNames.TryGetValue(key, out var entityName))
            {
                entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
                    inbox.EntityTypeId,
                    (int)inbox.FkLinkedAccountId,
                    cancellationToken
                );

                entityNames[key] = entityName;
            }

            if (!entityNumbers.TryGetValue(key, out var entityNumber))
            {
                entityNumber = await applicationRequestSharedService.GetEntityLicenseAndUnionNumberByTypeAsync(
                    inbox.EntityTypeId,
                    (int)inbox.FkLinkedAccountId,
                    cancellationToken
                );

                entityNumbers[key] = entityNumber;
            }

            inbox.EntityAr = entityName.NameAr ?? inbox.EntityAr;
            inbox.EntityEn = entityName.NameEn ?? inbox.EntityEn;
            inbox.EntityUnionNumber = entityNumber.UnionNumber;
        }

        return result;
    }
}
