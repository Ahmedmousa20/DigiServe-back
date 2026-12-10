using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table("AccompanyingConsumptive_New", Schema = nameof(Summit))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class AccompanyingConsumptive : SummitRequest
{
    #region main props
    /// <summary>
    /// عدد المشاركين الدوليين
    /// </summary>
    public int InternationalParticipantsCount { get; set; }

    /// <summary>
    /// عدد المشاركين المحليين
    /// </summary>
    public int LocalParticipantsCount { get; set; }

    /// <summary>
    ///  المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

    /// <summary>
    /// هل يوجد معرض مصاحب للفعالية خاص بالرعاة والمشاركين والداعمين فقط
    /// </summary>
    public bool HasSponsorsAndParticipantsExhibition { get; set; }

    /// <summary>
    /// عدد الجهات العارضة داخل المملكة
    /// </summary>
    public int? LocalExhibitorsCount { get; set; }

    /// <summary>
    /// عدد الجهات العارضة خارج المملكة
    /// </summary>
    public int? InternationalExhibitorsCount { get; set; }

    /// <summary>
    /// المساحة الإجمالية المخطط تأجيرها للرعاة والمشاركين والداعمين
    /// </summary>
    public decimal? TotalPlannedAllocatedArea { get; set; }
    public decimal? AmountOfRentedSpaceForParticipants { get; set; }
    public bool AgreeAllocateSpaceForFamiliesAndArtisans { get; set; }

    /// <summary>
    ///   منتجات اخري
    /// </summary>
    public string? OtherProduct { get; set; }

    #endregion
    #region many relations
    public ICollection<AccompanyingConsumptiveHall> Halls { get; set; } = new List<AccompanyingConsumptiveHall>();
    public ICollection<AccompanyingConsumptiveInternalSpeaker> AccompanyingConsumptiveInternalSpeakers { get; set; } =
        new List<AccompanyingConsumptiveInternalSpeaker>();
    public ICollection<AccompanyingConsumptiveTargetGroup> AccompanyingConsumptiveTargetGroups { get; set; } =
        new List<AccompanyingConsumptiveTargetGroup>();

    public ICollection<AccompanyingConsumptiveLocalPreviousEventLocation> AccompanyingConsumptiveLocalPreviousEventLocation { get; set; } =
        new List<AccompanyingConsumptiveLocalPreviousEventLocation>();
    public ICollection<AccompanyingConsumptiveMediaCoverageLevel> AccompanyingConsumptiveMediaCoverageLevels { get; set; } =
        new List<AccompanyingConsumptiveMediaCoverageLevel>();
    public ICollection<AccompanyingConsumptiveSideEvent> AccompanyingConsumptiveSideEvent { get; set; } =
        new List<AccompanyingConsumptiveSideEvent>();
    public ICollection<AccompanyingConsumptiveSponsors> AccompanyingConsumptiveSponsors { get; set; } =
        new List<AccompanyingConsumptiveSponsors>();
    public ICollection<AccompanyingConsumptiveTargetEntities> AccompanyingConsumptiveTargetEntities { get; set; } =
        new List<AccompanyingConsumptiveTargetEntities>();

    public ICollection<AccompanyingConsumptiveExternalSpeaker> AccompanyingConsumptiveExternalSpeakers { get; set; } =
        new List<AccompanyingConsumptiveExternalSpeaker>();
    public ICollection<AccompanyingConsumptiveParticipatingCountries> AccompanyingConsumptiveParticipatingCountries { get; set; } =
        new List<AccompanyingConsumptiveParticipatingCountries>();

    public ICollection<AccompanyingConsumptiveProduct> AccompanyingConsumptiveProducts { get; set; } =
        new List<AccompanyingConsumptiveProduct>();
    #endregion

    #region helper methods
    public void MergePlaceChanges(AccompanyingConsumptiveModification AccompanyingModification)
    {
        if (!AccompanyingModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = AccompanyingModification.FKCityId;
        FKLocationId = AccompanyingModification.FKLocationId;
        FKLocationCategoryId = AccompanyingModification.FKLocationCategoryId;
        FKRegionId = AccompanyingModification.FKRegionId;
        NumberRegions = AccompanyingModification.NumberRegions;
        BokkEventLocationDocId = AccompanyingModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = AccompanyingModification.GeneralEventPlanDocId;
        WorkplanDocId = AccompanyingModification.WorkplanDocId;
        AmountOfRentedSpace = AccompanyingModification.AmountOfRentedSpace;
        IsLocationCategoryPermenant = AccompanyingModification.IsLocationCategoryPermenant;
        Neighborhood = AccompanyingModification.Neighborhood;
        Street = AccompanyingModification.Street;
        LocationDescription = AccompanyingModification.LocationDescription;
        LocationLink = AccompanyingModification.LocationLink;
        EventVenueSpace = AccompanyingModification.EventVenueSpace;
        NumberOfDisplayAreas = AccompanyingModification.NumberOfDisplayAreas;
        EventLayoutDocId = AccompanyingModification.EventLayoutDocId;
        MunicipalLicenseDocId = AccompanyingModification.MunicipalLicenseDocId;
        SiteOwnerApprovalDocId = AccompanyingModification.SiteOwnerApprovalDocId;

        Halls.Clear();
        foreach (var modificationHall in AccompanyingModification.Halls)
        {
            Halls.Add(new AccompanyingConsumptiveHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(AccompanyingConsumptiveModification AccompanyingModification)
    {
        if (!AccompanyingModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = AccompanyingModification.IssueDateGregorian;
        DueDateGregorian = AccompanyingModification.DueDateGregorian;
        IssueDateHijri = AccompanyingModification.IssueDateHijri;
        DueDateHijri = AccompanyingModification.DueDateHijri;
        TimeFrom = AccompanyingModification.TimeFrom;
        TimeTo = AccompanyingModification.TimeTo;

        // A new date makes the applicant upload the location files again (booking and general
        // plan, or no-objection and engineering layout for a temporary location)
        BokkEventLocationDocId = AccompanyingModification.BokkEventLocationDocId ?? BokkEventLocationDocId;
        GeneralEventPlanDocId = AccompanyingModification.GeneralEventPlanDocId ?? GeneralEventPlanDocId;
        MunicipalLicenseDocId = AccompanyingModification.MunicipalLicenseDocId ?? MunicipalLicenseDocId;
        EventLayoutDocId = AccompanyingModification.EventLayoutDocId ?? EventLayoutDocId;
    }

    public void MergeNameChanges(AccompanyingConsumptiveModification AccompanyingModification)
    {
        NameAr = AccompanyingModification.NameAr;
        NameEn = AccompanyingModification.NameEn;
    }
    #endregion
}
