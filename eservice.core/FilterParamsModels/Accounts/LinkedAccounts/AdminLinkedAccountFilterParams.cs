namespace core.FilterParamsModels.Accounts.LinkedAccounts;

/// <summary>
/// Filter of the admin linked accounts list (EF endpoint <c>api/linked-accounts/admin-paging</c>).
/// Kept apart from <see cref="LinkedAccountFilterParams"/>, whose properties are passed as
/// parameters to the Accounts_LinkedAccount_GetAllLinkedAccount stored procedure.
/// </summary>
public class AdminLinkedAccountFilterParams : LinkedAccountFilterParams
{
    public string? RequestNumber { get; set; }
}
