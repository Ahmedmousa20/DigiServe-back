using Core.Entities;

namespace core.Entities.Services.Exhibition;

public class ExhibitionRequestFiles : TransactionEntityBase
{
    public string DocId { get; set; }
    public string DocName { get; set; }
}
