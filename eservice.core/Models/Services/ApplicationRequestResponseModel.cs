namespace core.Models.Services;

public sealed class ApplicationRequestResponseModel
{
    public string RequestNumber { get; set; }
    public string ApplicationNumber { get; set; }
    public int ProcessId { get; set; }
    public int FKServiceId { get; set; }
    public string FullNameAr { get; set; }
    public string FullNameEn { get; set; }
    public string HostPlaceAr { get; set; }
    public string HostPlaceEn { get; set; }
    public int FkStatusId { get; set; }
    public string? ParentRequestNumber { get; set; }
    public int? LinkedAccountId { get; set; }
}
