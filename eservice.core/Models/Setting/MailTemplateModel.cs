using Core.Entities;

namespace core.Models.Setting;

public class MailTemplateModel : TransactionEntityBaseWithoutReleations
{
    public string? Address { get; set; }
    public string? AddressAr { get; set; }
    public int? FkMessageTypeId { get; set; }
    public string? MessageTypeE { get; set; }
    public string? MessageTypeAr { get; set; }

    //public MessageType? MessageType { get; set; }
    public string? Description { get; set; }
    public string? DescriptionAr { get; set; }
    public bool? IsActive { get; set; }
}
