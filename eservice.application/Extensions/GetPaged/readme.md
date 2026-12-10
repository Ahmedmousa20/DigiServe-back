# Querying Extensions Suite

**Arabic / English**

## الفكرة العامة | Overview
هذه الحزمة تفصل مخاوف الاستعلام (Includes / Search / Filters / Sort / Projection / Paging) إلى وحدات نظيفة وقابلة للاختبار.  
This suite separates query concerns into clean, testable units.

## المجلدات | Folders
- **Abstractions**: الواجهات والسياق (IQueryPipeline, QueryContext)  
  Interfaces & context
- **Core**: تنفيذ الـ Pipeline  
  Pipeline implementation
- **Includes**: تطبيق `Include` بأمان  
  Safe string-based `Include`
- **Search**: البحث العام بـ `EF.Functions.Like`  
  Global LIKE search
- **Filters**: فلاتر القيم والمدى  
  Value & range filters
- **Sorting**: فرز ديناميكي بحقل واحد  
  Single-field sorting
- **Paging**: تقسيم صفحات مع الإجمالي  
  Paging with total count
- **Projection**: بناء `Select` ديناميكي  
  Dynamic selector builder
- **Utils**: أدوات مشتركة (Reflection/Convert/Expressions)  
  Shared helpers

## لماذا؟ | Why?
- **أمان**: دعم قوائم بيضاء لكل نوع عملية.  
  Whitelists for secure fields.
- **أداء**: استخدام `Select` خفيف وLIKE قابل للفهرسة نسبيًا.  
  Lean selects & EF LIKE.
- **قابلية الصيانة**: كل وحدة في ملف مستقل.  
  Maintainable, testable.

## الاستخدام السريع | Quick Start
```csharp
// Build pipeline
var pipeline = new QueryPipeline<User>(db.Users.AsNoTracking())
  .WithGlobalSearch(req.GlobalSearch, allowedColumns: new[] { "FullName", "Email" })
  .WithFilters(req.Filters, req.RangeFilters, allowedFields: new[] { "CityId", "IsActive" })
  .WithIncludes(req.Includes, allowedIncludes: new[] { "Department" })
  .WithSort(req.Sort, allowedFields: new[] { "CreatedAt", "FullName" });

// Projection
var q = pipeline.Source;
if (req.Select is { Columns.Count: > 0 })
{
    var selector = DynamicSelectExtensions.BuildSelector<User, UserVm>(
        req.Select.Columns,
        allowedSourcePaths: new[] { "Id", "FullName", "Department.Name" },
        allowedDestProps:    new[] { "Id", "name", "departmentName" }
    );
    var page = await q.ToPagedAsync(req.Page, req.PageSize, selector, ct);
}
else
{
    var page = await q.ToPagedAsync(req.Page, req.PageSize, ct);
}

أفضل الممارسات | Best Practices

فعّل قوائم بيضاء لكل من: Search/Filters/Sort/Select/Includes.

استخدم AsNoTracking() لسيناريوهات القراءة.

أضف فرز افتراضي ثابت لو لم يُحدَّد Sort.

اجعل PageSize بحد أقصى معقول (مثل 200).

اختبار | Testing

اختبر التحويلات (ConvertUtils) مع ثقافات مختلفة.

تأكد من رفض الأعمدة غير المسموحة في الـ whitelists.

غطِّ سيناريوهات in/notIn مع أنواع Nullable.
