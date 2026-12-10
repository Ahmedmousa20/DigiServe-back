namespace core.Models.Login;

/// <summary>
/// Write model for an internal user. Holds only the fields the back office is allowed to edit —
/// national id, user name, e-mail and phone are fixed once the account has been created — so that
/// adding a field to <see cref="InternalUserProfileModel"/> can never start writing a column by accident.
/// </summary>
public class UpdateInternalUserProfileModel
{
    /// <summary>Identity id of the account being updated.</summary>
    public string FkUserId { get; set; }
    public string FullNameEn { get; set; }
    public string FullNameAr { get; set; }
    public int? FkJobId { get; set; }
    public int? FkDepartmentId { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Role ids the user should end up with. <c>null</c> leaves the roles untouched.</summary>
    public List<string>? RolesToUser { get; set; }
}
