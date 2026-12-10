using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialParticipatingCountries), Schema = nameof(Summit))]
public class AccompanyingCommercialParticipatingCountries : SummitParticipatingCountries
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial AccompanyingCommercial { get; set; }
}
