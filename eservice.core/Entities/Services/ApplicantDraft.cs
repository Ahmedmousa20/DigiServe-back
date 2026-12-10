using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace core.Entities.Services;

[Table(nameof(ApplicantDraft), Schema = nameof(Services))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class ApplicantDraft : TransactionEntityBase
{
    public int FKLinkedAccountId { get; set; }
    public ServiceType ServiceType { get; set; }

    public string RequestNumber { get; set; }
    public string JsonValue { get; set; }

    [ForeignKey(nameof(FKLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }
}
