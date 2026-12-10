namespace core.Models.Services.Summit.Steps;

public class SummitSpeakersParticipantsModel : SummitSpeakersParticipantsDataModel
{
    public ICollection<SummitExternalSpeakerModel>? SummitExternalSpeaker { get; set; } =
        new List<SummitExternalSpeakerModel>();
    public ICollection<SummitInternalSpeakerModel>? SummitInternalSpeaker { get; set; } =
        new List<SummitInternalSpeakerModel>();

    public ICollection<SummitParticipatingCountriesModel> SummitParticipatingCountries { get; set; } =
        new List<SummitParticipatingCountriesModel>();
}
