namespace Core.Enum;

public static class StatusEnums
{
    public enum DraftEnum
    {
        DELETE_AFTER_HOURS = 2,
    }

    public enum EventStatusEnum
    {
        WAITING_DUTY_OFFICER = 1,
        WAITING_APPROVAL = 2,
        VALID_EVENT = 6,
        REJECTED_EVENT = 7,
        LIVE_EVENT = 5,
    }

    public enum ContactUsMessageActionEnum
    {
        UNDER_PROCESSING = 8,
        REJECTED = 9,
        REPLIED = 10,
    }

    public enum LinkedAcountStatus
    {
        WAITING_FOR_LINKED = 16,
        LINKED_ACCOUNT = 17,
        CANCELED_ACCOUNT = 18,
    }
}
