using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Admin.Lookup;
using core.Models.services.Meetings.New.WriteModels;
using Core.Models.Setting;

namespace core.Models.services.Meetings.New.ReadModels;

public sealed record MeetingHostPlaceReadModel : MeetingHostPlaceModel
{
    public MeetingHostPlaceReadModel(MeetingHostPlaceModel original)
        : base(original) { }

    public MeetingHostPlaceReadModel() { }

    public LookupModel Region { get; set; }
    public SubLookupModel City { get; set; }
    public EnumValueModel LocationCategory { get; set; }
    public ReadCapabilitiesHeadquarterModel Location { get; set; }
    public List<HallModel> RequestHalls { get; set; } = new();
}
