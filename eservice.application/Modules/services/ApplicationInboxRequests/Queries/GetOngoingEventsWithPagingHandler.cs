using core.FilterParamsModels.services;
using core.Models.services;
using Core.SharedModels.Response;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static Core.Enum.StatusEnums;

namespace services.Modules.services.ApplicationInboxRequests.Queries;

public class GetOngoingEventsWithPagingHandler(Lazy<ApplicationDBContext> context)
    : IRequestHandler<GetOngoingEventsWithPagingQuery, PaginatedResult<ApplicantInboxRequestModel>>
{
    private readonly Lazy<ApplicationDBContext> _context = context;

    public async Task<PaginatedResult<ApplicantInboxRequestModel>> Handle(
        GetOngoingEventsWithPagingQuery request,
        CancellationToken cancellationToken
    )
    {
        var filter = request.Filter ?? new LiveEventFilterParams();
        var paging = request.Paging;
        var today = DateTime.UtcNow.Date;

        var query = _context.Value.ApplicationInboxRequests.AsNoTracking().AsQueryable();

        // ✅ Always Status = 5
        query = query.Where(e => e.FKStatusId == (int)EventStatusEnum.LIVE_EVENT);

        // ✅ Always ongoing (today between start & end)
        query = query.Where(e =>
            e.IssueDateGregorian != null
            && e.DueDateGregorian != null
            && e.IssueDateGregorian.Value.Date <= today
            && e.DueDateGregorian.Value.Date >= today
        );
        // ✅ Optional user filters
        if (filter.DateFrom.HasValue)
            query = query.Where(e => e.IssueDateGregorian >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(e => e.IssueDateGregorian <= filter.DateTo.Value);

        if (filter.DateFrom.HasValue)
            query = query.Where(e => e.DueDateGregorian >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(e => e.DueDateGregorian <= filter.DateTo.Value);

        if (filter.FKServiceId.HasValue)
            query = query.Where(e => e.FKServiceId == filter.FKServiceId);

        query = query.OrderByDescending(e => e.IssueDateGregorian);

        // ✅ Pagination
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((paging.PageNumber - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(e => new ApplicantInboxRequestModel
            {
                Id = e.Id,
                NameAr = e.NameAr,
                NameEn = e.NameEn,
                CityAr = e.CityAr,
                CityEn = e.CityEn,
                EntityAr = e.EntityAr,
                EntityEn = e.EntityEn,
                IssueDate = e.IssueDateGregorian,
                ServiceNameAr = e.ServiceNameAr,
                ServiceNameEn = e.ServiceNameEn,
                HostPlaceAr = e.HostPlaceAr,
                HostPlaceEn = e.HostPlaceEn,
                DueDate = e.DueDateGregorian,
                ShortName = e.ShortName,
                RequestNumber = e.RequestNumber,
                FKStatusId = e.FKStatusId,
                FKServiceId = e.FKServiceId,
                ProcessId = e.ProcessId,
                ApplicationNumber = e.ApplicationNumber,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<ApplicantInboxRequestModel>
        {
            List = items,
            PaginationInfo = new PagingInfo
            {
                TotalItems = totalCount,
                PageSize = paging.PageSize,
                CurrentPage = paging.PageNumber,
            },
        };
    }
}
