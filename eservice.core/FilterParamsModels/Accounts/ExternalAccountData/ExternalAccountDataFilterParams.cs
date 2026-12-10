using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.ExternalAccountData;

public class ExternalAccountDataFilterParams : BaseFilterParams
{
    public string? UserName { get; set; }
    public string? CommercialRecord { get; set; }
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public string? Email { get; set; }
    public string? RequestNumber { get; set; }
    public override string Schema => nameof(Accounts);
}
