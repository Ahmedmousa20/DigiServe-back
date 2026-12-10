using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.LinkedAccounts;

public class LinkedAccountExternalUsersFilterParams : BaseFilterParams
{
    public string? ManagerPhone { get; set; }
    public string? ManagerNameEn { get; set; }
    public string? ManagerNameAr { get; set; }
    public string? EntityTypeNameEn { get; set; }
    public string? EntityTypeNameAr { get; set; }
    public string? CompanyNameAr { get; set; }
    public string? CompanyNameEn { get; set; }
    public string? ManagerEmail { get; set; }
    public bool? IsServiceSuspended { get; set; }

    public override string Schema => "Accounts";
}
