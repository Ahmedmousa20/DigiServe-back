using core.Models.Orders;

namespace core.Models.Accounts.Governmentals;

public sealed class ReadGovernmentalModel
{
    public int Id { get; set; }

    /// <summary>
    /// تصنيف الجهة
    /// </summary>
    public string OrganizationCategory { get; set; }

    /// <summary>
    /// اسم الجهة
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// صندوق البريد
    /// </summary>
    public string Mailbox { get; set; }

    /// <summary>
    /// الهاتف
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// الفاكس
    /// </summary>
    public string FaxCode { get; set; }

    /// <summary>
    /// البريد الالكتروني للجهة
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// رقم المبني
    /// </summary>
    public string BuildingNumber { get; set; }

    /// <summary>
    /// الرمز البريدي
    /// </summary>
    public string MailboxCode { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    public string Destrict { get; set; }

    /// <summary>
    ///  الشارع
    /// </summary>
    public string Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    public string SubNumber { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    public string ShortAddress { get; set; }

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// الموافقة
    /// </summary>
    public bool RulesAndTermsAcceptance { get; set; }

    /// <summary>
    /// مرفق  التفويض
    /// </summary>
    public string? AuthorizationLetterAttachmentDocId { get; set; }

    public LinkedAccountModel LinkedAccount { get; set; }
    public int FkLinkedAccountId { get; set; }
}
