using Core.Models.FileUpload;

namespace Services.FileUpload;

public interface IFileUploadService
{
    Task<string> Upload(FileUploadModel file);
    Task<string> UploadMulti(List<FileUploadModel> files);

    Task<bool> Remove(string AttachmentsId);
    Task<FileDownloadResult> Download(string AttachmentsId);
    Task<List<FileDownloadResult>> DownloadMultiple(List<string> AttachmentsId);
    Task<List<string>> TransferToPortal(List<string> AttachmentsIds);
}
