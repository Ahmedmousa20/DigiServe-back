using Core.FilterParamsModels;
using static core.Enum.Enum;

namespace core.FilterParamsModels.services;

public class ServicesCalenderFilterParams : BaseFilterParams
{
    public int? FkRequestId { get; set; }
    public string? RequestNumber { get; set; }
    public CalenderDocType? DocType { get; set; }

    public override string Schema => nameof(services);
}
