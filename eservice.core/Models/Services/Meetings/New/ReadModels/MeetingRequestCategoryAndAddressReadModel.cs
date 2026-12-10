using core.Models.Admin.Lookup;
using core.Models.Admin.Master;
using core.Models.EconomicClassification;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.New.ReadModels;

public record MeetingRequestCategoryAndAddressReadModel : MeetingRequestCategoryAndAddressModel
{
    public MeetingRequestCategoryAndAddressReadModel(MeetingRequestCategoryAndAddressModel original)
        : base(original) { }

    public MeetingRequestCategoryAndAddressReadModel() { }

    public DateTime CreationDate { get; set; }
    public ServiceModel Service { get; set; }
    public EconomicSectionModel EconomicSection { get; set; }
    public ClassificationGroupModel Group { get; set; }
    public CategoryModel Category { get; set; }
    public LookupModel ActiveParticipant { get; set; }
    public LookupModel LevelOfMediaCoveragesSepratedByComma { get; set; }
    public LookupModel ParticipantType { get; set; }
}
