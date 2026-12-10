using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.services;
using Core.Entities;
using static core.Enum.Enum;

namespace core.Entities.Services;
[Table(nameof(ServicesCalender), Schema = nameof(Services))]
public class ServicesCalender : TransactionEntityBase
{
    public int FkRequestId { get; set; }
    public string RequestNumber { get; set; }
    public string DocId { get; set; }
    public CalenderDocType DocType { get; set; }

    /// <summary>
    /// الإقرار بالموافقة على شروط رفع المحتوى (تبويب الإقرارات)
    /// </summary>
    public bool CalenderDeclaration { get; set; }

    [ForeignKey(nameof(FkRequestId))]
    public ApplicationInboxRequest ApplicationInboxRequest { get; set; }

}
