using AutoMapper;
using core.Abstractions;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Extensions.GetPage.Filters;
using services.Extensions.GetPage.Search;
using services.Extensions.GetPage.Sorting;
using services.Extensions.GetPaged.Includes;
using services.Extensions.GetPaged.Policy;

namespace services.Generic.CQRS.Queries.GetPaged
{
    internal class GetPagedHandler<TEntity, TModel>(IMapper mapper, IGenericRepository<TEntity> repository)
        : IRequestHandler<GetPagedQuery<TEntity, TModel>, PagedResult<TModel>>
        where TEntity : class, IEntityMarker
        where TModel : class, IModelMarker
    {
        // حد أقصى للـ PageSize (عدّله حسب مشروعك)
        private const int MaxPageSize = 200;

        public async Task<PagedResult<TModel>> Handle(
            GetPagedQuery<TEntity, TModel> request,
            CancellationToken cancellationToken
        )
        {
            var r = request.pagedRequest;
            var policy = request.PolicyType is not null
                ? Activator.CreateInstance(request.PolicyType) as IGetPagedFieldPolicy
                : null;

            // Base query (لازم تبقى بدون تتبّع)
            IQueryable<TEntity> q = repository.Query().AsNoTracking();

            // ================
            // Global Search
            // ================
            if (r.GlobalSearch is { Value.Length: > 0 })
            {
                q = q.ApplyDynamicSearch(
                    r.GlobalSearch,
                    allowedColumns: null // حط whitelist لو حابب
                );
            }

            // ================
            // Filters / RangeFilters
            // ================
            var hasBasicFilters = r.Filters is { Count: > 0 };
            var hasRangeFilters = r.RangeFilters is { Count: > 0 };

            if (hasBasicFilters || hasRangeFilters)
            {
                q = q.ApplyAllFilters(
                    r.Filters ?? new List<FilterRule>(),
                    r.RangeFilters ?? new List<RangeFilterRule>(),
                    allowedFields: policy.AllowedFilterFields
                );
            }

            // ================
            // Total BEFORE includes/paging
            // ================
            var total = await q.CountAsync(cancellationToken);

            // ================
            // Paging params + clamp
            // ================
            var page = r.Page <= 0 ? 1 : r.Page;
            var pageSize = r.PageSize <= 0 ? 20 : r.PageSize;
            if (pageSize > MaxPageSize)
                pageSize = MaxPageSize;

            var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);

            // قفّل الصفحة على آخر صفحة متاحة (اختياري)
            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            // ================
            // Includes (اختياري)
            // ملاحظة: في أغلب الحالات مع ProjectTo/Select مش محتاج Include،
            // لأن EF هيحوّلها لـ SQL JOIN/SELECT مناسب.
            // سيبها لو عندك حالات بتستخدم الـ entity tracking أو تحتاج تحميل كيان كامل.
            // ================
            //if (r.Includes is { Count: > 0 })
            //{
            //    q = q.ApplyIncludes(
            //        r.Includes,
            //        allowedIncludes: null // حط whitelist لو حابب
            //    );
            //}

            // ================
            // Sort (يدعم عمود واحد حسب SortSpec الحالي)
            // لو عايز multi-sort أو dot-path، استخدم النسخة المتقدّمة من ApplySort اللي رفعتها لك قبل كده
            // ================
            if (r.Sort is { Field.Length: > 0 })
            {
                q = q.ApplySort(
                    r.Sort,
                    allowedSortFields: policy.AllowedSortFields // حط whitelist لو حابب
                );
            }

            // ================
            // Paging + Projection
            // ================
            // ================ دمج select + includes إلى dot-paths ================
            //var mergedColumnSpecs = DynamicSelectExtensions.MergeSelectAndIncludesToColumnSpecs(
            //    r.Select?.Columns,
            //    r.Includes,
            //    allowedIncludeColumns: null, // ضع whitelist لأعمدة الـ navigations لو حابب
            //    allowedRootColumns: null     // ضع whitelist لأعمدة الجذر لو حابب
            //);

            //List<TModel> items;

            //if (mergedColumnSpecs.Count > 0)
            //{
            //    // Projection ديناميكي من الأعمدة الموحّدة
            //    var selector = DynamicSelectExtensions.BuildSelector<TEntity, TModel>(
            //        mergedColumnSpecs,
            //        allowedSourcePaths: null,  // اربطها بالـ whitelist نفس اللي فوق لو عاوز
            //        allowedDestProps: null
            //    );

            //    items = await q
            //        .Skip((page - 1) * pageSize)
            //        .Take(pageSize)
            //        .Select(selector)
            //        .ToListAsync(cancellationToken);
            //}
            //else
            //{
            //    // Fallback ثابت على AutoMapper
            //    items = await q
            //        .Skip((page - 1) * pageSize)
            //        .Take(pageSize)
            //        .ProjectTo<TModel>(mapper.ConfigurationProvider)
            //        .ToListAsync(cancellationToken);
            //}

            // هل عندك projection ديناميكي؟
            // قبل Projection
            if ((r.Select is null || r.Select.Columns is null || r.Select.Columns.Count == 0))
            {
                throw new FluentValidation.ValidationException(
                    new[]
                    {
                        new FluentValidation.Results.ValidationFailure(
                            "pagedRequest",
                            "الرجاء إرسال Select.Columns 1 على الأقل."
                        ),
                    }
                );
            }

            List<TModel> items;
            var selector = IncludeSelectorBuilder.BuildSelectorFromIncludes<TEntity, TModel>(
                rootColumns: r.Select?.Columns,
                includes: r.Includes,
                policy.AllowedSelectFields
            );

            items = await q.Skip((page - 1) * pageSize).Take(pageSize).Select(selector).ToListAsync(cancellationToken);

            //else
            //{
            //    items = await q
            //        .Skip((page - 1) * pageSize)
            //        .Take(pageSize)
            //        .ProjectTo<TModel>(mapper.ConfigurationProvider)
            //        .ToListAsync(cancellationToken);
            //}

            // ================
            // Navigation flags
            // ================
            var hasNext = page < totalPages;
            var hasPrev = page > 1;

            return new PagedResult<TModel>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize,
            };
        }
    }
}
