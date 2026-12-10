namespace core.Models.Services;

public sealed class CreateServicesCalenderModel : IModelMarker
{
    public int? FkRequestId { get; set; }
    public string? RequestNumber { get; set; }
    public List<ServicesCalenderDocModel> Docs { get; set; } = new();
    public bool CalenderDeclaration { get; set; }
}
