namespace services.Extensions.GetPaged.Policy;
public interface IGetPagedFieldPolicy
{
    List<string>? AllowedFilterFields { get; }
    List<string>? AllowedSortFields { get; }
    List<string>? AllowedSelectFields { get; }
    List<string>? AllowedIncludeFields { get; }       // جدول + أعمدة
    List<string>? AllowedRootColumns { get; }         // الأعمدة الأساسية في الـ root entity
}
