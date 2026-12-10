namespace core.Models.Services.Cancellation.WriteModels;

public class CancellationGeneralDataModel : IModelMarker
{
    public int? Id { get; set; }
    public string? RequestNumber { get; set; }
    public string ParentRequestNumber { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public string ShortName { get; set; }
    public string CancellationReason { get; set; }
    public string AttachmentUrl { get; set; }

    public int FKServiceId { get; set; }
}
