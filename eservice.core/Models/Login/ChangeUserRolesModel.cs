namespace core.Models.Login;

public class ChangeUserRolesModel
{
    /// <summary>
    /// Identity id of the account whose roles are changing. Preferred over <see cref="Email"/>,
    /// which is not unique across accounts.
    /// </summary>
    public string? FkUserId { get; set; }

    public string Email { get; set; }
    public List<string> RolesToUser { get; set; }
}
