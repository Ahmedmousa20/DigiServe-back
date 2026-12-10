namespace core.Models.Portal;

/// <summary>
/// جسم الطلب المرسل إلى بوابة سيجا الإلكترونية عند حذف الفعالية
/// Body of POST api/event/eservice/remove on the SCEGA admin API. <see cref="RequestNumber"/> carries the
/// application number, which is the identifier the portal knows the event by - see
/// <c>AddPortalEventModel.RequestNumber</c>.
/// </summary>
public sealed class RemovePortalEventModel
{
    public string? RequestNumber { get; set; }
}
