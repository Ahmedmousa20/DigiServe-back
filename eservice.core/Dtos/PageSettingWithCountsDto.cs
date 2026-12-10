namespace core.Dtos;

public class PageSettingWithCountsDto<T>
{
    public IEnumerable<T> Data { get; set; }
    public DashboardCountDto Counts { get; set; }
}
