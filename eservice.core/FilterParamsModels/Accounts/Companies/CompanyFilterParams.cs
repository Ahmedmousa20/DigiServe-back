using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.Companies;

public class CompanyFilterParams : BaseFilterParams
{
    public int? Id { get; set; }

    public override string Schema => "Orders";
}
