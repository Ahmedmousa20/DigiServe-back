namespace services.Enum;

public enum ServiceType
{
    // =========================
    // Parents
    // =========================
    MeetingsLicense = 1,
    ExhibitionsLicense = 2,
    ConferencesLicense = 3,

    // =========================
    // Children - Meetings
    // =========================
    Meeting = 4,
    Workshop = 5,
    TrainingCourse = 6,
    Lecture = 7,

    // =========================
    // Children - Exhibitions
    // =========================
    TradeExhibition = 8,
    ConsumerGoodsExhibition = 9,
    AuctionExhibition = 10,
    AwarenessExhibition = 11,
    IntroductoryExhibition = 12,
    NonProfitExhibition = 13,
    JobFair = 14,

    // =========================
    // Children - Conferences
    // =========================
    CommercialForum = 15,
    Conference = 16,
    Forum = 17,
    Seminar = 18,
    ConsumptiveForum = 19
}
