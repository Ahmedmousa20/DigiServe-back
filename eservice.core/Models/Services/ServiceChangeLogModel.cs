using System.ComponentModel.DataAnnotations;

namespace core.Models.Services;

public class ServiceChangeLogModel
{
    public int? TRowNumber { get; set; }

    [Required]
    public Guid TransactionId { get; set; }

    [StringLength(128)]
    public string? RequestID { get; set; }

    [StringLength(128)]
    public string? FKStatusNew { get; set; }

    [StringLength(128)]
    public string? FKStatusOld { get; set; }

    [StringLength(128)]
    public string? FieldName { get; set; }
    public string? FieldValueWas { get; set; }
    public string? FieldValueIs { get; set; }
    public DateTime? DateModified { get; set; }

    [StringLength(256)]
    public string? ChangeUserID { get; set; }

    [StringLength(256)]
    public string? ChangeUserName { get; set; }

    [StringLength(250)]
    public string? RequestType { get; set; }
    public bool? IsAttachment { get; set; }
}
