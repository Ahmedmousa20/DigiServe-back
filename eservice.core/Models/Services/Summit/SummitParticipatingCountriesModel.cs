using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit;

public class SummitParticipatingCountriesModel
{
    public int FKCountryId { get; set; }
    public LookupModel Country { get; set; }
}
