using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Forums.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Summit.Forums.New;

[Table("Forum_New", Schema = nameof(Summit))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class Forum : SummitRequest
{
    #region main props
    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

    /// <summary>
    ///  المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

    /// <summary>
    ///هل يوجد معرض مصاحب للفعالية خاص بالرعاة و المشاركين و الداعمين فقط
    /// </summary>
    public bool? HasAccompanyingExhibition { get; set; }

    /// <summary>
    /// عدد الجهات العارضه داخل المملكه
    /// </summary>
    public int? InternationalParticipantsCount { get; set; }

    /// <summary>
    /// عدد الجهات العارضه خارج المملكه
    /// </summary>
    public int? LocalParticipantsCount { get; set; }
    public decimal? AmountOfRentedSpaceForParticipants { get; set; }
    #endregion

    #region many relations
    public ICollection<ForumHall> Halls { get; set; } = new List<ForumHall>();
    public ICollection<ForumInternalSpeaker> ForumInternalSpeakers { get; set; } = new List<ForumInternalSpeaker>();
    public ICollection<ForumTargetGroups> ForumTargetGroups { get; set; } = new List<ForumTargetGroups>();

    public ICollection<ForumInternationalPreviousEventLocation> ForumInternationalPreviousEventLocation { get; set; } =
        new List<ForumInternationalPreviousEventLocation>();
    public ICollection<ForumLocalPreviousEventLocation> ForumLocalPreviousEventLocation { get; set; } =
        new List<ForumLocalPreviousEventLocation>();
    public ICollection<ForumMediaCoverageLevel> ForumMediaCoverageLevels { get; set; } =
        new List<ForumMediaCoverageLevel>();
    public ICollection<ForumSideEvent> ForumSideEvent { get; set; } = new List<ForumSideEvent>();
    public ICollection<ForumSponsors> ForumSponsors { get; set; } = new List<ForumSponsors>();
    public ICollection<ForumTargetEntities> ForumTargetEntities { get; set; } = new List<ForumTargetEntities>();
    public ICollection<ForumExternalSpeaker> ForumExternalSpeaker { get; set; } = new List<ForumExternalSpeaker>();
    public ICollection<ForumParticipatingCountries> ForumParticipatingCountries { get; set; } =
        new List<ForumParticipatingCountries>();
    #endregion

    #region helper methods
    public void MergePlaceChanges(ForumModification ForumModification)
    {
        if (!ForumModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = ForumModification.FKCityId;
        FKLocationId = ForumModification.FKLocationId;
        FKLocationCategoryId = ForumModification.FKLocationCategoryId;
        FKRegionId = ForumModification.FKRegionId;
        NumberRegions = ForumModification.NumberRegions;
        BokkEventLocationDocId = ForumModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = ForumModification.GeneralEventPlanDocId;
        WorkplanDocId = ForumModification.WorkplanDocId;
        AmountOfRentedSpace = ForumModification.AmountOfRentedSpace;
        IsLocationCategoryPermenant = ForumModification.IsLocationCategoryPermenant;
        Neighborhood = ForumModification.Neighborhood;
        Street = ForumModification.Street;
        LocationDescription = ForumModification.LocationDescription;
        LocationLink = ForumModification.LocationLink;
        EventVenueSpace = ForumModification.EventVenueSpace;
        NumberOfDisplayAreas = ForumModification.NumberOfDisplayAreas;
        EventLayoutDocId = ForumModification.EventLayoutDocId;
        MunicipalLicenseDocId = ForumModification.MunicipalLicenseDocId;
        SiteOwnerApprovalDocId = ForumModification.SiteOwnerApprovalDocId;

        Halls.Clear();
        foreach (var modificationHall in ForumModification.Halls)
        {
            Halls.Add(new ForumHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(ForumModification ForumModification)
    {
        if (!ForumModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = ForumModification.IssueDateGregorian;
        DueDateGregorian = ForumModification.DueDateGregorian;
        IssueDateHijri = ForumModification.IssueDateHijri;
        DueDateHijri = ForumModification.DueDateHijri;
        TimeFrom = ForumModification.TimeFrom;
        TimeTo = ForumModification.TimeTo;

        // A new date makes the applicant upload the location files again (booking and general
        // plan, or no-objection and engineering layout for a temporary location)
        BokkEventLocationDocId = ForumModification.BokkEventLocationDocId ?? BokkEventLocationDocId;
        GeneralEventPlanDocId = ForumModification.GeneralEventPlanDocId ?? GeneralEventPlanDocId;
        MunicipalLicenseDocId = ForumModification.MunicipalLicenseDocId ?? MunicipalLicenseDocId;
        EventLayoutDocId = ForumModification.EventLayoutDocId ?? EventLayoutDocId;
    }

    public void MergeNameChanges(ForumModification ForumModification)
    {
        NameAr = ForumModification.NameAr;
        NameEn = ForumModification.NameEn;
    }
    #endregion
}
