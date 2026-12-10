namespace core.Models.Services;

public sealed record ServiceAttachmentModel
{
    public ServiceAttachmentModel()
    {
        Urls = new List<string>();
    }

    public ServiceAttachmentModel(List<string> urls)
    {
        Urls = urls ?? new List<string>();
    }

    public List<string> Urls { get; set; }
}
