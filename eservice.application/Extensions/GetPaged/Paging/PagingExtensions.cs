using System.Linq.Expressions;
using core.Models.SharedModels.Response.GetPagedResult;
using Microsoft.EntityFrameworkCore;

namespace services.Extensions.GetPage.Paging;
/// <summary>
/// 🇸🇦 امتدادات التقسيم إلى صفحات (مع إرجاع إجمالي السجلات).
/// 🇬🇧 Paging helpers (returns total count as well).
/// </summary>
public static class PagingExtensions
{
    public static async Task<PagedResult<T>> ToPagedAsync<T>(this IQueryable<T> q, int page, int pageSize, CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 20;

        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }

    public static async Task<PagedResult<TOut>> ToPagedAsync<T, TOut>(this IQueryable<T> q, int page, int pageSize, Expression<Func<T, TOut>> selector, CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 20;

        var total = await q.CountAsync(ct);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).Select(selector).ToListAsync(ct);

        return new PagedResult<TOut> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
}

#region Example Usage
/*
var result = await q.ToPagedAsync(page, pageSize, ct);
// أو مع Select:
var result = await q.ToPagedAsync(page, pageSize, x => new UserVm { Id = x.Id, Name = x.Name }, ct);
*/
#endregion
