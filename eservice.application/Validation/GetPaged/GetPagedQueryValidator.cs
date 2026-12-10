//using core.Abstractions;
//using FluentValidation;
//using services.Generic.CQRS.Queries.GetPaged;

//namespace services.Validation.GetPaged;
//// Validator عام يعمل على كل TEntity,TModel بشرط كونهما I*Marker
//public class GetPagedQueryValidator<TEntity, TModel>
//    : AbstractValidator<GetPagedQuery<TEntity, TModel>>
//    where TEntity : class, IEntityMarker
//    where TModel : class, IModelMarker
//{
//    private const int MaxPageSize = 500;

//    public GetPagedQueryValidator()
//    {
//        RuleFor(x => x.pagedRequest)
//            .NotNull().WithMessage("يجب إرسال جسم الطلب (pagedRequest).");

//        // Page & PageSize
//        RuleFor(x => x.pagedRequest.Page)
//            .GreaterThan(0).WithMessage("رقم الصفحة يجب أن يكون أكبر من صفر.");

//        RuleFor(x => x.pagedRequest.PageSize)
//            .GreaterThan(0).WithMessage("PageSize يجب أن يكون > 0.")
//            .LessThanOrEqualTo(MaxPageSize).WithMessage($"لا يمكن طلب أكثر من {MaxPageSize} عنصر في الصفحة.");

//        //至少 لازم Select أو Includes (تقدر تغيّر السياسة هنا حسب رغبتك)
//        RuleFor(x => x.pagedRequest)
//            .Must(req => (req.Select is { Columns.Count: > 0 } && req.Select!.Columns!.Any(c => !string.IsNullOrWhiteSpace(c)))
//                      || (req.Includes is { Count: > 0 } && req.Includes!.Any(i => !string.IsNullOrWhiteSpace(i.Table))))
//            .WithMessage("الرجاء إرسال Select.Columns (عمود واحد على الأقل) أو Includes بجدول واحد على الأقل.");

//        // Select.Columns (لو موجود)
//        When(x => x.pagedRequest.Select is not null, () =>
//        {
//            RuleFor(x => x.pagedRequest.Select!.Columns)
//                .Must(cols => cols is { Count: > 0 } && cols.All(c => !string.IsNullOrWhiteSpace(c)))
//                .WithMessage("Select.Columns يجب أن يحتوي على أعمدة صالحة (بدون قيم فارغة).");
//        });

//        // Sort (لو موجود)
//        When(x => x.pagedRequest.Sort is not null, () =>
//        {
//            RuleFor(x => x.pagedRequest.Sort!.Field)
//                .NotEmpty().WithMessage("Sort.Field مطلوب عند استخدام Sort.");

//            RuleFor(x => x.pagedRequest.Sort!.Dir)
//                .Must(d => string.IsNullOrWhiteSpace(d) || d is "asc" or "desc")
//                .WithMessage("Sort.Dir يجب أن يكون 'asc' أو 'desc'.");
//        });

//        // Includes (لو موجودة)
//        When(x => x.pagedRequest.Includes is not null, () =>
//        {
//            RuleForEach(x => x.pagedRequest.Includes!)
//                .ChildRules(inc =>
//                {
//                    inc.RuleFor(i => i.Table)
//                       .NotEmpty().WithMessage("Include.Table مطلوب.");

//                    // اختيارية: لو ارسلت SelectColumns تأكد انها غير فارغة/مسافة
//                    inc.RuleFor(i => i.SelectColumns)
//                       .Must(cols => cols == null || cols.All(c => !string.IsNullOrWhiteSpace(c)))
//                       .WithMessage("Include.SelectColumns يحتوي قيم فارغة.");
//                });
//        });

//        // GlobalSearch (لو موجود)
//        When(x => x.pagedRequest.GlobalSearch is not null, () =>
//        {
//            RuleFor(x => x.pagedRequest.GlobalSearch!.Value)
//                .NotEmpty().WithMessage("GlobalSearch.Value لا يجب أن يكون فارغًا عندما يتم إرساله.");
//            RuleFor(x => x.pagedRequest.GlobalSearch!.Columns)
//                .Must(cols => cols is { Count: > 0 } && cols.All(c => !string.IsNullOrWhiteSpace(c)))
//                .WithMessage("GlobalSearch.Columns يجب أن يحتوي أعمدة صالحة.");
//        });

//        // RangeFilters & Filters (أساسية – بس نمنع حقول فارغة)
//        When(x => x.pagedRequest.Filters is not null, () =>
//        {
//            RuleForEach(x => x.pagedRequest.Filters!)
//                .ChildRules(fr =>
//                {
//                    fr.RuleFor(f => f.Field).NotEmpty().WithMessage("Filter.Field مطلوب.");
//                    fr.RuleFor(f => f.Operator).NotEmpty().WithMessage("Filter.Operator مطلوب.");
//                    // ملاحظة: ممكن تضيف قواعد لتقييد Operators المقبولة لو حابب
//                });
//        });

//        When(x => x.pagedRequest.RangeFilters is not null, () =>
//        {
//            RuleForEach(x => x.pagedRequest.RangeFilters!)
//                .ChildRules(rf =>
//                {
//                    rf.RuleFor(r => r.Field).NotEmpty().WithMessage("Range.Field مطلوب.");
//                    rf.RuleFor(r => r.From).Must(_ => true); // اتركها مرنة
//                    rf.RuleFor(r => r.To).Must(_ => true);
//                });
//        });
//    }
//}
