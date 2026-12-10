using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Auth;

[Table(nameof(NafathCredential), Schema = "Auth"), PrimaryKey(nameof(Id))]
public sealed class NafathCredential
{
    public int Id { get; set; }
    public string TransactionId { get; set; }
    public string Code { get; set; }
    public string NationalId { get; set; }
    public DateTime CreationDate { get; set; }
}
