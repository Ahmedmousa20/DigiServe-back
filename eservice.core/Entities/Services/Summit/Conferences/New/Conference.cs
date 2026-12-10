using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Conferences.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Summit.Conferences.New;

[Table("Conference_New", Schema = nameof(Summit))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class Conference : SummitRequest
{
    #region main props
    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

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

    /// <summary>
    /// مقدار المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

    public decimal? AmountOfRentedSpaceForParticipants { get; set; }

    #endregion

    #region many relations
    public ICollection<ConferenceHall> Halls { get; set; } = new List<ConferenceHall>();
    public ICollection<ConferenceInternalSpeaker> ConferenceInternalSpeakers { get; set; } =
        new List<ConferenceInternalSpeaker>();
    public ICollection<ConferenceTargetGroups> ConferenceTargetGroups { get; set; } =
        new List<ConferenceTargetGroups>();

    public ICollection<ConferenceInternationalPreviousEventLocation> ConferenceInternationalPreviousEventLocation { get; set; } =
        new List<ConferenceInternationalPreviousEventLocation>();
    public ICollection<ConferenceLocalPreviousEventLocation> ConferenceLocalPreviousEventLocation { get; set; } =
        new List<ConferenceLocalPreviousEventLocation>();
    public ICollection<ConferenceMediaCoverageLevel> ConferenceMediaCoverageLevels { get; set; } =
        new List<ConferenceMediaCoverageLevel>();
    public ICollection<ConferenceSideEvent> ConferenceSideEvent { get; set; } = new List<ConferenceSideEvent>();
    public ICollection<ConferenceSponsors> ConferenceSponsors { get; set; } = new List<ConferenceSponsors>();
    public ICollection<ConferenceTargetEntities> ConferenceTargetEntities { get; set; } =
        new List<ConferenceTargetEntities>();
    public ICollection<ConferenceExternalSpeaker> ConferenceExternalSpeaker { get; set; } =
        new List<ConferenceExternalSpeaker>();
    public ICollection<ConferenceParticipatingCountries> ConferenceParticipatingCountries { get; set; } =
        new List<ConferenceParticipatingCountries>();
    #endregion

    #region helper methods
    public void MergePlaceChanges(ConferenceModification ConferenceModification)
    {
        if (!ConferenceModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");

        FKCityId = ConferenceModification.FKCityId;
        FKLocationId = ConferenceModification.FKLocationId;
        FKLocationCategoryId = ConferenceModification.FKLocationCategoryId;
        FKRegionId = ConferenceModification.FKRegionId;
        NumberRegions = ConferenceModification.NumberRegions;
        BokkEventLocationDocId = ConferenceModification.BokkEventLocationDocId;
        GeneralEventPlanDocId = ConferenceModification.GeneralEventPlanDocId;
        WorkplanDocId = ConferenceModification.WorkplanDocId;
        AmountOfRentedSpace = ConferenceModification.AmountOfRentedSpace;
        IsLocationCategoryPermenant = ConferenceModification.IsLocationCategoryPermenant;
        Neighborhood = ConferenceModification.Neighborhood;
        Street = ConferenceModification.Street;
        LocationDescription = ConferenceModification.LocationDescription;
        LocationLink = ConferenceModification.LocationLink;
        EventVenueSpace = ConferenceModification.EventVenueSpace;
        NumberOfDisplayAreas = ConferenceModification.NumberOfDisplayAreas;
        EventLayoutDocId = ConferenceModification.EventLayoutDocId;
        MunicipalLicenseDocId = ConferenceModification.MunicipalLicenseDocId;
        SiteOwnerApprovalDocId = ConferenceModification.SiteOwnerApprovalDocId;

        Halls.Clear();
        foreach (var modificationHall in ConferenceModification.Halls)
        {
            Halls.Add(new ConferenceHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(ConferenceModification ConferenceModification)
    {
        if (!ConferenceModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = ConferenceModification.IssueDateGregorian;
        DueDateGregorian = ConferenceModification.DueDateGregorian;
        IssueDateHijri = ConferenceModification.IssueDateHijri;
        DueDateHijri = ConferenceModification.DueDateHijri;
        TimeFrom = ConferenceModification.TimeFrom;
        TimeTo = ConferenceModification.TimeTo;

        // A new date makes the applicant upload the location files again (booking and general
        // plan, or no-objection and engineering layout for a temporary location)
        BokkEventLocationDocId = ConferenceModification.BokkEventLocationDocId ?? BokkEventLocationDocId;
        GeneralEventPlanDocId = ConferenceModification.GeneralEventPlanDocId ?? GeneralEventPlanDocId;
        MunicipalLicenseDocId = ConferenceModification.MunicipalLicenseDocId ?? MunicipalLicenseDocId;
        EventLayoutDocId = ConferenceModification.EventLayoutDocId ?? EventLayoutDocId;
    }

    public void MergeNameChanges(ConferenceModification ConferenceModification)
    {
        NameAr = ConferenceModification.NameAr;
        NameEn = ConferenceModification.NameEn;
    }
    #endregion
}
