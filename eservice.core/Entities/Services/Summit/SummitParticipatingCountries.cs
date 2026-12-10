using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

public class SummitParticipatingCountries : TransactionEntityBase
{
    public int FKCountryId { get; set; }

    [ForeignKey(nameof(FKCountryId))]
    public LookUp Country { get; set; }
}
