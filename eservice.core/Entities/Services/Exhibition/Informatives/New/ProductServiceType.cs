using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(ProductServiceType), Schema = nameof(Exhibition))]
public class ProductServiceType : TransactionEntityBase
{
    public int FkInformativeId { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }

    [ForeignKey(nameof(FkInformativeId))]
    public Informative informative { get; set; }
}
