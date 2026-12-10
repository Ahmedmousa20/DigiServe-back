namespace Core.FilterParamsModels.Master;

public class RateFilterParams : BaseFilterParams
{
    public int? RateNumber { get; set; }

    public string? Reason { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreationDate { get; set; }

    public override string Schema => "Master";
}
