using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.AccompanyingCommercials.Modification;

public class AccompanyingCommercialModificationCreateModel : SummitModificationCreateModel
{
    public int? FKAccompanyingCommercialId { get; set; } = default!;
}
