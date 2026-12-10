namespace core.Models.Auth;

public sealed class NafathCredentialModel
{
    public int Id { get; set; }
    public string TransactionId { get; set; }
    public string Code { get; set; }
    public string NationalId { get; set; }
}
