using core.Models.Admin.Lookup;
using core.Models.services.Meetings.New.ReadModels;

namespace core.Models.Services.Meetings.Internships.New.ReadModels;

public sealed record InternshipCategoryAndAddressReadModel : MeetingRequestCategoryAndAddressReadModel
{
    public int? FKInternshipTypeId { get; set; }

    public string? OrganizationTechnicalVocationalInternshipDocId { get; set; }
    public string? ProfessionalAccreditationNumber { get; set; }
    public LookupModel InternshipType { get; set; }
}
