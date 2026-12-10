using Core.Entities;

namespace Core.Models.Admin.Master;

public class ContactUsModel : TransactionEntityBaseWithoutReleations
{
    public int FkLookupId { get; set; }
    public string ContactReason { get; set; }
}
