using Core.Models.FileUpload;
using Services.FileUpload;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers.FileUpload;

[Route("api/fileupload")]
[ApiController]
public class FileUploadController(IFileUploadService service) : ControllerBase
{
    [HttpPost("Upload"), DisableRequestSizeLimit]
    public async Task<IActionResult> Upload(FileUploadModel model)
    {
        var result = await service.Upload(model);
        return Ok(result);
    }

    [HttpPost("UploadMulti"), DisableRequestSizeLimit]
    public async Task<IActionResult> UploadMulti(List<FileUploadModel> model)
    {
        var result = await service.UploadMulti(model);
        return Ok(result);
    }

    [HttpGet("Download")]
    public async Task<IActionResult> Download(string AttachmentsId)
    {
        var result = await service.Download(AttachmentsId);

        if (result == null)
        {
            var response = new ApiResponse((int)StatusCodeValue.Not_Found, data: result);
            return Ok(response);
        }

        return File(result.FileBytes, result.ContentType, result.FileName);
    }

    [HttpPost("DownloadMultiple")]
    public async Task<IActionResult> DownloadMultiple(List<string> attachmentsIds)
    {
        var result = await service.DownloadMultiple(attachmentsIds);
        if (result == null)
        {
            var response = new ApiResponse((int)StatusCodeValue.Not_Found, data: result);
            return Ok(response);
        }
        return Ok(result);
    }

    /// <summary>
    /// Takes e-service file-server doc ids, downloads those files and pushes them to the portal file server.
    /// </summary>
    [HttpPost("TransferToPortal"), DisableRequestSizeLimit, AllowAnonymous]
    public async Task<IActionResult> TransferToPortal(List<string> attachmentsIds)
    {
        var result = await service.TransferToPortal(attachmentsIds);
        return Ok(result);
    }

    [HttpGet("Remove")]
    public async Task<IActionResult> Remove(string AttachmentsId)
    {
        var result = await service.Remove(AttachmentsId);
        if (result)
        {
            var response = new ApiResponse((int)StatusCodeValue.Success, data: "File Deleted");
            return Ok(response);
        }
        else
        {
            var response = new ApiResponse((int)StatusCodeValue.Not_Found, data: "File not Found");
            return Ok(response);
        }
    }
}
