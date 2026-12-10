using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Seminars.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Summit.Seminars.New;

[Table("Seminar_New", Schema = nameof(Summit))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class Seminar : SummitRequest
{
    #region main props
    /// <summary>
    ///  المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }
    #endregion
    #region many relations
    public ICollection<SeminarHall> Halls { get; set; } = new List<SeminarHall>();
    public ICollection<SeminarInternalSpeaker> SeminarInternalSpeakers { get; set; } =
        new List<SeminarInternalSpeaker>();
    public ICollection<SeminarExternalSpeaker> SeminarExternalSpeakers { get; set; } =
        new List<SeminarExternalSpeaker>();
    public ICollection<SeminarTargetGroups> SeminarTargetGroups { get; set; } = new List<SeminarTargetGroups>();

    public ICollection<SeminarInternationalPreviousEventLocation> SeminarInternationalPreviousEventLocation { get; set; } =
        new List<SeminarInternationalPreviousEventLocation>();
    public ICollection<SeminarLocalPreviousEventLocation> SeminarLocalPreviousEventLocation { get; set; } =
        new List<SeminarLocalPreviousEventLocation>();
    public ICollection<SeminarMediaCoverageLevel> SeminarMediaCoverageLevels { get; set; } =
        new List<SeminarMediaCoverageLevel>();
    public ICollection<SeminarSideEvent> SeminarSideEvent { get; set; } = new List<SeminarSideEvent>();
    public ICollection<SeminarSponsors> SeminarSponsors { get; set; } = new List<SeminarSponsors>();
    public ICollection<SeminarTargetEntities> SeminarTargetEntities { get; set; } = new List<SeminarTargetEntities>();
    public ICollection<SeminarParticipatingCountries> SeminarParticipatingCountries { get; set; } =
        new List<SeminarParticipatingCountries>();
    #endregion

    #region helper methods
    public void MergePlaceChanges(SeminarModification SeminarModification)
    {
        if (!SeminarModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = SeminarModification.FKCityId;
        FKLocationId = SeminarModification.FKLocationId;
        FKLocationCategoryId = SeminarModification.FKLocationCategoryId;
        FKRegionId = SeminarModification.FKRegionId;
        NumberRegions = SeminarModification.NumberRegions;
        BokkEventLocationDocId = SeminarModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = SeminarModification.GeneralEventPlanDocId;
        WorkplanDocId = SeminarModification.WorkplanDocId;
        AmountOfRentedSpace = SeminarModification.AmountOfRentedSpace;
        IsLocationCategoryPermenant = SeminarModification.IsLocationCategoryPermenant;
        Neighborhood = SeminarModification.Neighborhood;
        Street = SeminarModification.Street;
        LocationDescription = SeminarModification.LocationDescription;
        LocationLink = SeminarModification.LocationLink;
        EventVenueSpace = SeminarModification.EventVenueSpace;
        NumberOfDisplayAreas = SeminarModification.NumberOfDisplayAreas;
        EventLayoutDocId = SeminarModification.EventLayoutDocId;
        MunicipalLicenseDocId = SeminarModification.MunicipalLicenseDocId;
        SiteOwnerApprovalDocId = SeminarModification.SiteOwnerApprovalDocId;

        Halls.Clear();
        foreach (var modificationHall in SeminarModification.Halls)
        {
            Halls.Add(new SeminarHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(SeminarModification SeminarModification)
    {
        if (!SeminarModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = SeminarModification.IssueDateGregorian;
        DueDateGregorian = SeminarModification.DueDateGregorian;
        IssueDateHijri = SeminarModification.IssueDateHijri;
        DueDateHijri = SeminarModification.DueDateHijri;
        TimeFrom = SeminarModification.TimeFrom;
        TimeTo = SeminarModification.TimeTo;

        // A new date makes the applicant upload the location files again (booking and general
        // plan, or no-objection and engineering layout for a temporary location)
        BokkEventLocationDocId = SeminarModification.BokkEventLocationDocId ?? BokkEventLocationDocId;
        GeneralEventPlanDocId = SeminarModification.GeneralEventPlanDocId ?? GeneralEventPlanDocId;
        MunicipalLicenseDocId = SeminarModification.MunicipalLicenseDocId ?? MunicipalLicenseDocId;
        EventLayoutDocId = SeminarModification.EventLayoutDocId ?? EventLayoutDocId;
    }

    public void MergeNameChanges(SeminarModification SeminarModification)
    {
        NameAr = SeminarModification.NameAr;
        NameEn = SeminarModification.NameEn;
    }
    #endregion
}
