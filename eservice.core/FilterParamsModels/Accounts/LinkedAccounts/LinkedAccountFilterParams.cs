using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.LinkedAccounts;

public class LinkedAccountFilterParams : BaseFilterParams
{
    public int? EntityTypeId { get; set; }
    public int? Id { get; set; }

    public string? EntityName { get; set; }
    public string? ManagerName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? CommercialRecord { get; set; }
    public string? IdOrPassport { get; set; }
    public int? StatusId { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreationDate { get; set; }

    public override string Schema => "Accounts";
}
