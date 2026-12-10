using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup
{
    public class LookupTypeFilterParam : BaseFilterParams
    {
        public string? TypeAr { get; set; }
        public string? TypeEn { get; set; }
        public bool? IsActive { get; set; }

        public override string Schema => "Lookup";
    }
}
