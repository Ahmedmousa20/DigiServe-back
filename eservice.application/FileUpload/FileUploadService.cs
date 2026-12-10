using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Core.Models.FileUpload;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Services.FileUpload;

public class FileUploadService : IFileUploadService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions StreamingJsonOptions = new(JsonSerializerDefaults.Web);

    public FileUploadService(
        IConfiguration configuration,
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor
    )
    {
        _configuration = configuration;
        _httpClient = httpClient;
    }

    public async Task<string> Upload(FileUploadModel file)
    {
        var fileResult = await UploadWithoutLogin(file);
        if (fileResult.IsSuccessStatusCode)
        {
            string responseBody = await fileResult.Content.ReadAsStringAsync();
            // Do something with responseBody (JSON, plain text, etc.)
            return responseBody;
        }
        else
        {
            // Handle failure (log, throw, etc.)
            string error = await fileResult.Content.ReadAsStringAsync();
            throw new Exception($"Upload failed: {fileResult.StatusCode} - {error}");
        }
    }

    public async Task<string> UploadMulti(List<FileUploadModel> files)
    {
        var fileResult = await UploadMultiWithoutLogin(files);
        if (fileResult.IsSuccessStatusCode)
        {
            var responseBody = await fileResult.Content.ReadAsStringAsync();
            // Do something with responseBody (JSON, plain text, etc.)
            return responseBody;
        }
        else
        {
            // Handle failure (log, throw, etc.)
            string error = await fileResult.Content.ReadAsStringAsync();
            throw new Exception($"Upload failed: {fileResult.StatusCode} - {error}");
        }
    }

    public async Task<bool> Remove(string AttachmentsId)
    {
        var fileResult = await _httpClient.GetAsync(_configuration["FileConfiguration:RemoveUrl"] + AttachmentsId);
        if (fileResult.IsSuccessStatusCode)
            return true;
        else
            return false;
    }

    public async Task<FileDownloadResult> Download(string AttachmentsId)
    {
        var url = _configuration["FileConfiguration:DownloadUrl"] + AttachmentsId;

        var fileResult = await _httpClient.GetAsync(url);

        if (fileResult.IsSuccessStatusCode)
        {
            var fileBytes = await fileResult.Content.ReadAsByteArrayAsync();
            var contentType = fileResult.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
            var fileName = fileResult.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "downloaded-file";

            return new FileDownloadResult
            {
                FileBytes = fileBytes,
                ContentType = contentType,
                FileName = fileName,
            };
        }
        else
        {
            // Log error or throw
            return null;
        }
    }

    public async Task<List<FileDownloadResult>> DownloadMultiple(List<string> files)
    {
        var fileResult = await DownloadMultiWithoutLogin(files);
        return fileResult;
    }

    /// <summary>
    /// Pulls files from the e-service file server by their attachment (doc) ids and re-uploads them
    /// to the portal file server in a single multi-upload call, returning the ids the portal assigned.
    /// </summary>
    public async Task<List<string>> TransferToPortal(List<string> AttachmentsIds)
    {
        var results = new List<string>();

        if (AttachmentsIds == null || AttachmentsIds.Count == 0)
            return results;

        var files = await DownloadMultiWithoutLogin(AttachmentsIds);

        if (files.Count == 0)
            throw new Exception("No files were returned by the e-service file server for the requested ids.");

        var portalUploadUrl = _configuration["PortalFileConfiguration:UploadUrl"];

        if (string.IsNullOrWhiteSpace(portalUploadUrl))
            throw new Exception("PortalFileConfiguration:UploadUrl is not configured.");

        // The portal multi-upload endpoint expects the same shape as our own UploadMulti:
        // a list of name / mimeType / stream (base64).
        var portalModels = files
            .Select(file => new FileUploadModel
            {
                Name = file.FileName,
                MimeType = file.ContentType,
                Stream = Convert.ToBase64String(file.FileBytes),
            })
            .ToList();

        var serializedObj = JsonConvert.SerializeObject(
            portalModels,
            new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() }
        );
        var strContent = new StringContent(serializedObj, Encoding.UTF8, "application/json");
        var portalResult = await _httpClient.PostAsync(portalUploadUrl, strContent);
        var responseBody = await portalResult.Content.ReadAsStringAsync();

        if (!portalResult.IsSuccessStatusCode)
            throw new Exception(
                $"Portal upload failed for '{string.Join("', '", files.Select(x => x.FileName))}': "
                    + $"{portalResult.StatusCode} - {responseBody}"
            );

        // The portal answers with [{ "FileID": "..." }, ...] in the same order as the uploaded files.
        var uploaded = ParsePortalUploadResults(responseBody);

        if (uploaded.Count != files.Count)
            throw new Exception(
                $"Portal upload returned {uploaded.Count} result(s) for {files.Count} uploaded file(s): {responseBody}"
            );

        for (var index = 0; index < uploaded.Count; index++)
        {
            var fileId = uploaded[index].FileID;

            if (string.IsNullOrWhiteSpace(fileId))
                throw new Exception($"Portal upload for '{files[index].FileName}' returned no FileID: {responseBody}");

            results.Add(fileId);
        }

        return results;
    }

    /// <summary>
    /// The portal echoes its file-server answer through <c>Ok(string)</c>, which reaches us either as raw JSON
    /// or as a JSON-encoded string - and for a multi-upload as an array whose entries are themselves
    /// JSON-encoded strings - so unwrap every layer before deserializing.
    /// </summary>
    private static List<FileUploadResult> ParsePortalUploadResults(string responseBody)
    {
        var token = ParsePortalToken(responseBody);

        if (token.Type == JTokenType.Object)
            return [token.ToObject<FileUploadResult>()!];

        if (token.Type != JTokenType.Array)
            throw new Exception($"Portal upload returned an unexpected response: {responseBody}");

        var results = new List<FileUploadResult>();

        foreach (var item in (JArray)token)
        {
            // Each entry may itself be a JSON-encoded string: ["{ \"FileID\": \"...\" }", ...].
            var element = item.Type == JTokenType.String ? ParsePortalToken(item.Value<string>()) : item;

            if (element.Type != JTokenType.Object)
                throw new Exception($"Portal upload returned an unexpected entry: {item}");

            results.Add(element.ToObject<FileUploadResult>()!);
        }

        return results;
    }

    /// <summary>
    /// Unwraps any number of JSON-string layers the formatters may have added, then parses the inner JSON.
    /// </summary>
    private static JToken ParsePortalToken(string? value)
    {
        var payload = value?.Trim();

        if (string.IsNullOrEmpty(payload))
            throw new Exception("Portal upload returned an empty response.");

        var token = JToken.Parse(payload);

        while (token.Type == JTokenType.String)
        {
            payload = token.Value<string>()?.Trim();

            if (string.IsNullOrEmpty(payload))
                throw new Exception("Portal upload returned an empty response.");

            token = JToken.Parse(payload);
        }

        return token;
    }

    private async Task<HttpResponseMessage> UploadWithoutLogin(FileUploadModel file)
    {
        // Stream the (camelCase) JSON straight into the request instead of building a huge string in memory.
        var content = JsonContent.Create(file, options: StreamingJsonOptions);
        var fileResult = await _httpClient.PostAsync(_configuration["FileConfiguration:UploadUrl"], content);
        return fileResult;
    }

    private async Task<HttpResponseMessage> UploadMultiWithoutLogin(List<FileUploadModel> files)
    {
        var content = JsonContent.Create(files, options: StreamingJsonOptions);
        var fileResult = await _httpClient.PostAsync(_configuration["FileConfiguration:UploadMultiUrl"], content);
        return fileResult;
    }

    private async Task<List<FileDownloadResult>> DownloadMultiWithoutLogin(List<string> ids)
    {
        var filesResponse = await _httpClient.PostAsJsonAsync(
            _configuration["FileConfiguration:DownloadMultiUrl"],
            ids
        );

        if (!filesResponse.IsSuccessStatusCode)
        {
            // Optionally log error
            return new List<FileDownloadResult>();
        }

        var results = await filesResponse.Content.ReadFromJsonAsync<List<FileDownloadResult>>();

        if (results == null)
            return new List<FileDownloadResult>();

        //foreach (var file in results)
        //{
        //    // Optionally save to disk
        //    await File.WriteAllBytesAsync(file.FileName, file.FileBytes);
        //}

        return results;
    }
}
