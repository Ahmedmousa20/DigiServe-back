namespace core.Models.Services;

public class RelatedRequestsModel
{
    public int Id { get; set; }
    public string RequestNumber { get; set; }
    public string StatusNameAr { get; set; }
    public string StatusNameEn { get; set; }
    public string ProcessNameAr { get; set; }
    public string ProcessNameEn { get; set; }
    public DateTime CreationDate { get; set; }

    public string ApplicationNumber { get; set; }

    public int FKStatusId { get; set; }
    public int ProcessId { get; set; }
    public int FKServiceId { get; set; }
}
