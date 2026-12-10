using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Entities.Services.Meetings.Workshops.New;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Workshops;

[Table("Workshop_New", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class Workshop : MeetingRequest, IModelMarker
{
    public Workshop() { }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }

    public ICollection<WorkshopHall> Halls { get; set; } = new List<WorkshopHall>();
    public ICollection<WorkshopMediaCoverageLevel> WorkshopMediaCoverageLevels { get; set; } =
        new List<WorkshopMediaCoverageLevel>();
    public ICollection<WorkshopModification> WorkshopModifications { get; set; } = new List<WorkshopModification>();

    public bool GuaranteeingDirectLicenseIssuanceForGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50;
    }

    public bool GuaranteeingDirectLicenseIssuanceForNonGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50 && !IsGovernmentAgency;
    }

    public void MergePlaceChanges(WorkshopModification workshopModification)
    {
        if (!workshopModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");
        FKCityId = workshopModification.FKCityId.Value;
        FKLocationId = workshopModification.FKLocationId.Value;
        FKLocationCategoryId = workshopModification.FKLocationCategoryId.Value;
        FKRegionId = workshopModification.FKRegionId.Value;
        NumberRegions = workshopModification.NumberRegions.Value;
        AmountOfRentedArea = workshopModification.AmountOfRentedArea.Value;

        Halls.Clear();

        foreach (var modificationHall in workshopModification.WorkshopModificationHalls)
        {
            Halls.Add(new WorkshopHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(WorkshopModification workshopModification)
    {
        if (!workshopModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = workshopModification.IssueDateGregorian.Value;
        DueDateGregorian = workshopModification.DueDateGregorian.Value;
        IssueDateHijri = workshopModification.IssueDateHijri;
        DueDateHijri = workshopModification.DueDateHijri;
        IssueAppointment = workshopModification.IssueAppointment.Value;
        DueAppointment = workshopModification.DueAppointment.Value;
    }

    public void MergeNameChanges(WorkshopModification workshopModification)
    {
        NameAr = workshopModification.NameAr;
        NameEn = workshopModification.NameEn;
        ShortName = workshopModification.ShortName;
    }
}
