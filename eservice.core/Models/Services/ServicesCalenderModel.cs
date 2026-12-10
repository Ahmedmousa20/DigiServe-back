using Core.Entities;
using static core.Enum.Enum;

namespace core.Models.Services;
public class ServicesCalenderModel : TransactionEntityBase
{
    public int? FkRequestId { get; set; }
    public string? RequestNumber { get; set; }
    public string? DocId { get; set; }
    public CalenderDocType? DocType { get; set; }
    public bool CalenderDeclaration { get; set; }
}
