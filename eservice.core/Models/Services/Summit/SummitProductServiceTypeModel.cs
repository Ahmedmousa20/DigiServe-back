using Core.Entities;

namespace core.Models.services.Summit;

public class SummitProductServiceTypeModel : TransactionEntityBaseWithoutReleations
{
    public string Name { get; set; }
    public string Type { get; set; }
}
