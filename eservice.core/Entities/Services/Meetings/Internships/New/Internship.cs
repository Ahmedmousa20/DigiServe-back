using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Lookup;
using core.Entities.Services.Meetings.Internships.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Internships.New;

[Table("Internship_New", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class Internship : MeetingRequest, IModelMarker
{
    public Internship() { }

    public string? OrganizationTechnicalVocationalInternshipDocId { get; set; }

    /// <summary>
    /// رقم الاعتماد المهني
    /// </summary>
    public string? ProfessionalAccreditationNumber { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }

    public int FKInternshipTypeId { get; set; }

    [ForeignKey(nameof(FKInternshipTypeId))]
    public LookUp InternshipType { get; set; }

    public ICollection<InternshipHall> Halls { get; set; } = new List<InternshipHall>();
    public ICollection<InternshipMediaCoverageLevel> InternshipMediaCoverageLevels { get; set; } =
        new List<InternshipMediaCoverageLevel>();
    public ICollection<InternshipModification> InternshipModifications { get; set; } =
        new List<InternshipModification>();

    public bool GuaranteeingDirectLicenseIssuanceForGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50;
    }

    public bool GuaranteeingDirectLicenseIssuanceForNonGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50 && !IsGovernmentAgency;
    }

    public void MergePlaceChanges(InternshipModification internshipModification)
    {
        if (!internshipModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");
        FKCityId = internshipModification.FKCityId.Value;
        FKLocationId = internshipModification.FKLocationId.Value;
        FKLocationCategoryId = internshipModification.FKLocationCategoryId.Value;
        FKRegionId = internshipModification.FKRegionId.Value;
        NumberRegions = internshipModification.NumberRegions.Value;
        AmountOfRentedArea = internshipModification.AmountOfRentedArea.Value;
        Halls.Clear();

        foreach (var modificationHall in internshipModification.InternshipModificationHalls)
        {
            Halls.Add(new InternshipHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(InternshipModification internshipModification)
    {
        if (!internshipModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = internshipModification.IssueDateGregorian.Value;
        DueDateGregorian = internshipModification.DueDateGregorian.Value;
        IssueDateHijri = internshipModification.IssueDateHijri;
        DueDateHijri = internshipModification.DueDateHijri;
        IssueAppointment = internshipModification.IssueAppointment.Value;
        DueAppointment = internshipModification.DueAppointment.Value;
    }

    public void MergeNameChanges(InternshipModification internshipModification)
    {
        NameAr = internshipModification.NameAr;
        NameEn = internshipModification.NameEn;
        ShortName = internshipModification.ShortName;
    }
}
