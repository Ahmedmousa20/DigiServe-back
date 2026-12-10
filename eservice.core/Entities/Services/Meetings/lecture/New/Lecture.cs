using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.Speakers;
using core.Entities.Services.Meetings.Lecture.Modification;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Lecture.New;

[Table("Lecture_New", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class Lecture : MeetingRequest, IModelMarker
{
    public Lecture() { }

    public int? SpeakerId { get; set; }

    [ForeignKey(nameof(SpeakerId))]
    public Speaker? Speaker { get; set; }

    public ICollection<LectureHall> Halls { get; set; } = new List<LectureHall>();
    public ICollection<LectureMediaCoverageLevel> LectureMediaCoverageLevels { get; set; } =
        new List<LectureMediaCoverageLevel>();
    public ICollection<LectureModification> LectureModifications { get; set; } = new List<LectureModification>();

    public bool GuaranteeingDirectLicenseIssuanceForGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50;
    }

    public bool GuaranteeingDirectLicenseIssuanceForNonGovernmentAgency()
    {
        return (LocalAttendeesNumber + InternationalAttendeesNumber) <= 50 && !IsGovernmentAgency;
    }

    public void MergePlaceChanges(LectureModification lectureModification)
    {
        if (!lectureModification.IsPlaceChanged)
            throw new Exception("Fail to merge new place changes");
        FKCityId = lectureModification.FKCityId.Value;
        FKLocationId = lectureModification.FKLocationId.Value;
        FKLocationCategoryId = lectureModification.FKLocationCategoryId.Value;
        FKRegionId = lectureModification.FKRegionId.Value;
        NumberRegions = lectureModification.NumberRegions.Value;
        AmountOfRentedArea = lectureModification.AmountOfRentedArea.Value;
        Halls.Clear();

        foreach (var modificationHall in lectureModification.LectureModificationHalls)
        {
            Halls.Add(new LectureHall { FKHallId = modificationHall.FKHallId });
        }
    }

    public void MergeDateChanges(LectureModification lectureModification)
    {
        if (!lectureModification.IsDateChanged)
            throw new Exception("Fail to merge new date changes");

        IssueDateGregorian = lectureModification.IssueDateGregorian.Value;
        IssueDateHijri = lectureModification.Lecture.IssueDateHijri;
        IssueAppointment = lectureModification.IssueAppointment.Value;
        DueAppointment = lectureModification.DueAppointment.Value;
    }

    public void MergeNameChanges(LectureModification lectureModification)
    {
        NameAr = lectureModification.NameAr;
        NameEn = lectureModification.NameEn;
        ShortName = lectureModification.ShortName;
    }
}
