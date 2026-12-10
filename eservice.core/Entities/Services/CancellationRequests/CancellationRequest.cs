using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.CancellationRequest;

[Table(nameof(CancellationRequest), Schema = nameof(Services))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class CancellationRequest : TransactionEntityBase, IModelMarker
{
    [StringLength(50)]
    public string RequestNumber { get; set; }

    [StringLength(50)]
    public string ParentRequestNumber { get; set; }

    [StringLength(250)]
    public string CancellationReason { get; set; }

    [StringLength(250)]
    public string? AttachmentUrl { get; set; }

    public bool IsActive { get; set; }
    public bool ConditionsAndTermsApproval { get; init; }
    public bool FinancialFeesApproval { get; init; }
    public bool InformationCorrectApproval { get; init; }
}
