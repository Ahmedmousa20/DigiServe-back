namespace Core.FilterParamsModels;

public class LoginAuditFilterParams : BaseFilterParams
{
    public int? Id { get; set; }
    public string? UserName { get; set; }
    public string? UserId { get; set; }
    public string? UserIPAddress { get; set; }
    public string? NationalId { get; set; }
    public DateTime? LastLoginFrom { get; set; }
    public DateTime? LastLoginTo { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Job { get; set; }
    public string? Entity { get; set; }
    public bool? IsActive { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? FirstNameAr { get; set; }
    public string? LastName { get; set; }
    public string? LastNameAr { get; set; }

    public override string Schema => "Audit";
}
