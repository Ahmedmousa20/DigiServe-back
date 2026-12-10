using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Accounts.Governmentals;

[Table(nameof(Governmental), Schema = nameof(Accounts))]
public sealed class Governmental : TransactionEntityBase
{
    public int FkLinkedAccountId { get; set; }

    /// <summary>
    /// تصنيف الجهة
    /// </summary>
    [StringLength(250)]
    public string OrganizationCategory { get; set; }

    /// <summary>
    /// اسم الجهة
    /// </summary>
    [StringLength(250)]
    public string Name { get; set; }

    /// <summary>
    /// صندوق البريد
    /// </summary>
    [StringLength(250)]
    public string Mailbox { get; set; }

    /// <summary>
    /// الهاتف
    /// </summary>
    [StringLength(250)]
    public string Phone { get; set; }

    /// <summary>
    /// الفاكس
    /// </summary>
    [StringLength(250)]
    public string FaxCode { get; set; }

    /// <summary>
    /// البريد الالكتروني للجهة
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    [StringLength(250)]
    public string BuildingNumber { get; set; }

    /// <summary>
    /// الرمز البريدي
    /// </summary>
    [StringLength(250)]
    public string MailboxCode { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    [StringLength(250)]
    public string Destrict { get; set; }

    /// <summary>
    ///  الشارع
    /// </summary>
    [StringLength(250)]
    public string Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    [StringLength(250)]
    public string City { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    [StringLength(250)]
    public string SubNumber { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    [StringLength(250)]
    public string ShortAddress { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    [StringLength(250)]
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// الموافقة
    /// </summary>
    public bool RulesAndTermsAcceptance { get; set; }

    [ForeignKey(nameof(FkLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }

    /// <summary>
    /// مرفق  التفويض
    /// </summary>
    public string? AuthorizationLetterAttachmentDocId { get; set; }
}
