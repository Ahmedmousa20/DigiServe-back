using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.AccompanyingConsumptives.Modification;

public class AccompanyingConsumptiveModificationCreateModel : SummitModificationCreateModel
{
    public int? FKAccompanyingConsumptiveId { get; set; } = default!;
}
