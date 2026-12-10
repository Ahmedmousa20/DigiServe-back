namespace Core.Models.Notification;

public static class MessageConfig
{
    public static readonly int MinRoleKey = 2;
    public static readonly int MaxRoleKey = 7;
    public static readonly Dictionary<int, int> WaitingRoleKeyBasedOnStatus = new Dictionary<
        int,
        int
    >
    {
        //{statusId,roleKey}
        { 1, 2 },
        { 2, 3 },
        { 3, 4 },
        { 5, 5 },
        { 6, 6 },
        { 15, 9 },
        { 16, 9 },
    };
}
