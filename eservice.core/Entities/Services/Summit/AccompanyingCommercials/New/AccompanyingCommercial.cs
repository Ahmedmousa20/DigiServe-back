using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table("AccompanyingCommercial_New", Schema = nameof(Summit))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class AccompanyingCommercial : SummitRequest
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

    #endregion
    #region many relations
    public ICollection<AccompanyingCommercialHall> Halls { get; set; } = new List<AccompanyingCommercialHall>();
    public ICollection<AccompanyingCommercialInternalSpeaker> AccompanyingCommercialInternalSpeakers { get; set; } =
        new List<AccompanyingCommercialInternalSpeaker>();
    public ICollection<AccompanyingCommercialTargetGroup> AccompanyingCommercialTargetGroups { get; set; } =
        new List<AccompanyingCommercialTargetGroup>();

    public ICollection<AccompanyingCommercialLocalPreviousEventLocation> AccompanyingCommercialLocalPreviousEventLocation { get; set; } =
        new List<AccompanyingCommercialLocalPreviousEventLocation>();
    public ICollection<AccompanyingCommercialMediaCoverageLevel> AccompanyingCommercialMediaCoverageLevels { get; set; } =
        new List<AccompanyingCommercialMediaCoverageLevel>();
    public ICollection<AccompanyingCommercialSideEvent> AccompanyingCommercialSideEvent { get; set; } =
        new List<AccompanyingCommercialSideEvent>();
    public ICollection<AccompanyingCommercialSponsors> AccompanyingCommercialSponsors { get; set; } =
        new List<AccompanyingCommercialSponsors>();
    public ICollection<AccompanyingCommercialTargetEntities> AccompanyingCommercialTargetEntities { get; set; } =
        new List<AccompanyingCommercialTargetEntities>();
    public ICollection<AccompanyingCommercialInternationalPreviousEventLocation> AccompanyingCommercialInternationalPreviousEventLocation { get; set; } =
        new List<AccompanyingCommercialInternationalPreviousEventLocation>();

    public ICollection<AccompanyingCommercialExternalSpeaker> AccompanyingCommercialExternalSpeakers { get; set; } =
        new List<AccompanyingCommercialExternalSpeaker>();

    public ICollection<AccompanyingCommercialParticipatingCountries> AccompanyingCommercialParticipatingCountries { get; set; } =
        new List<AccompanyingCommercialParticipatingCountries>();

    public ICollection<AccompanyingCommercialProduct> AccompanyingCommercialProducts { get; set; } =
        new List<AccompanyingCommercialProduct>();
    #endregion
    #region helper methods
    public void MergePlaceChanges(AccompanyingCommercialModification AccompanyingModification)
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
            Halls.Add(new AccompanyingCommercialHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(AccompanyingCommercialModification AccompanyingModification)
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

    public void MergeNameChanges(AccompanyingCommercialModification AccompanyingModification)
    {
        NameAr = AccompanyingModification.NameAr;
        NameEn = AccompanyingModification.NameEn;
    }
    #endregion
}
