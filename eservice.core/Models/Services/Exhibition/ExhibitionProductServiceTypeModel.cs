using Core.Entities;

namespace core.Models.services.Exhibition;

public class ExhibitionProductServiceTypeModel : TransactionEntityBaseWithoutReleations
{
    public string Name { get; set; }
    public string Type { get; set; }
}
