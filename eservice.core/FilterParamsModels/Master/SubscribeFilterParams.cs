namespace Core.FilterParamsModels.Master;

public class SubscribeFilterParams : BaseFilterParams
{
    public string? Email { get; set; }

    public DateTime? CreationDate { get; set; }
    public bool? IsActive { get; set; }

    public override string Schema => "Master";
}
