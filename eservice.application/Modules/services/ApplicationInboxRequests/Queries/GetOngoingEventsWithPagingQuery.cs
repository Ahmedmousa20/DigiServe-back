using Core.FilterParamsModels;
using core.FilterParamsModels.services;
using core.Models.services;
using Core.SharedModels.Response;
using MediatR;

public record GetOngoingEventsWithPagingQuery(PagingAndSortingParams Paging, LiveEventFilterParams Filter)
    : IRequest<PaginatedResult<ApplicantInboxRequestModel>>;
