using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Internships.New.WriteModels;

public sealed record InternshipRequestCategoryAndAddressModel : MeetingRequestCategoryAndAddressModel
{
    public int? FkInternshipTypeId { get; set; }

    public string? OrganizationTechnicalVocationalInternshipDocId { get; set; }

    public string? ProfessionalAccreditationNumber { get; set; }
}
