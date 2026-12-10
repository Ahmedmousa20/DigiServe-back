using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services;

[Table(name: nameof(ServiceAttachment), Schema = nameof(Services))]
[Index(nameof(RequestNumber), IsUnique = false)]
public sealed class ServiceAttachment : TransactionEntityBase
{
    public string RequestNumber { get; set; }
    public string AttachmentUrl { get; set; }
}
