using Core.FilterParamsModels;
using core.FilterParamsModels.services;
using core.Models.services;
using Core.SharedModels.Response;
using MediatR;

public sealed class GetApplicantInboxWithStatusQuery : IRequest<PaginatedResult<ApplicantInboxRequestModel>>
{
    public int? ProfileId { get; }
    public ApplicantInboxFilterParams Filter { get; }
    public PagingAndSortingParams Paging { get; }

    public GetApplicantInboxWithStatusQuery(
        int? profileId,
        ApplicantInboxFilterParams filter,
        PagingAndSortingParams paging
    )
    {
        ProfileId = profileId;
        Filter = filter;
        Paging = paging;
    }
}
