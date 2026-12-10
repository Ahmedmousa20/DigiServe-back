using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Meetings.Gatherings.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Gatherings.New;

[Table("Gathering_New", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class Gathering : MeetingRequest, IEntityMarker, IModelMarker
{
    public Gathering() { }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }

    public ICollection<GatheringHall> Halls { get; set; } = new List<GatheringHall>();
    public ICollection<GatheringMediaCoverageLevel> GatheringMediaCoverageLevels { get; set; } =
        new List<GatheringMediaCoverageLevel>();

    public bool GuaranteeingDirectLicenseIssuanceForGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50;
    }

    public bool GuaranteeingDirectLicenseIssuanceForNonGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50 && !IsGovernmentAgency;
    }

    public void MergePlaceChanges(GatheringModification gatheringModification)
    {
        if (!gatheringModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");
        FKCityId = gatheringModification.FKCityId.Value;
        FKLocationId = gatheringModification.FKLocationId.Value;
        FKLocationCategoryId = gatheringModification.FKLocationCategoryId.Value;
        FKRegionId = gatheringModification.FKRegionId.Value;
        NumberRegions = gatheringModification.NumberRegions.Value;
        AmountOfRentedArea = gatheringModification.AmountOfRentedArea.Value;
        Halls.Clear();

        foreach (var modificationHall in gatheringModification.GatheringModificationHalls)
        {
            Halls.Add(new GatheringHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(GatheringModification gatheringModification)
    {
        if (!gatheringModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = gatheringModification.IssueDateGregorian.Value;
        DueDateGregorian = gatheringModification.DueDateGregorian.Value;
        IssueDateHijri = gatheringModification.IssueDateHijri;
        DueDateHijri = gatheringModification.DueDateHijri;
        IssueAppointment = gatheringModification.IssueAppointment.Value;
        DueAppointment = gatheringModification.DueAppointment.Value;
    }

    public void MergeNameChanges(GatheringModification gatheringModification)
    {
        NameAr = gatheringModification.NameAr;
        NameEn = gatheringModification.NameEn;
        ShortName = gatheringModification.ShortName;
    }
}
