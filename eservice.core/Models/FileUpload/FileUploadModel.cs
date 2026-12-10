namespace Core.Models.FileUpload;

public class FileUploadModel
{
    public string? Name { get; set; }
    public string? MimeType { get; set; }
    public string? Stream { get; set; }
}

public class FileDownloadResult
{
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public byte[] FileBytes { get; set; }
}
public class FileUploadResult
{
    public string FileID { get; set; }
    public string FileName { get; set; }
}
