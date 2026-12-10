namespace core.Models.ReplyMessages;

public sealed class ReplyMessageModel : IModelMarker
{
    public int Id { get; set; }
    public string InternalMessage { get; set; }
    public string ExternalMessage { get; set; }
    public string? RequestNumber { get; set; }
}
