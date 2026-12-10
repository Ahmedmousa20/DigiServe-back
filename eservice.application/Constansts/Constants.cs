using System.Text;
using Core.Exceptions;
using Core.SharedModels.Response;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Services.Error;
using static core.Enum.Enum;

namespace Services.Constants;

public class Constants
{
    public const string LanguageEN = "en-US";
    public const string LanguageAR = "ar-EG";

    public const string ContentTypeJson = "application/json";
    public const string ContentTypeText = "text/plain";
    public const string ALL_RECORDS = "-2";
    public const string TOKEN_HEADER_NAME = "x-ez-token";

    public Constants()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string GetResponseOk()
    {
        string s = "{\"result\":{\"result\":\"OK\"" + ",\"details\":\"" + "NO ERROR" + "\"}}";
        return s;
    }

    public string GetResponseOk(string message)
    {
        string s = "{\"result\":{\"result\":\"OK\"" + ",\"details\":\"" + message + "\"}}";
        return s;
    }

    public string GetResponseError(string error)
    {
        string s = "{\"result\":{\"result\":\"ERROR\"" + ",\"details\":\"" + error + "\"}}";
        return s;
    }

    public static string GetResponseGenericSuccess(dynamic Res)
    {
        string s = "{\"result\":{\"result\":\"OK\",\"details\":\"NO ERROR\"},\"items\": ";
        s = s + Res;
        s = s + "}";
        return s;
    }

    public static string GetResponseGenericSuccessFromSpWithPagingold(string Res)
    {
        string s = "{\"items\":";
        s = s + Res;
        s = s + "}";
        return s;
    }

    public string GetResponseNotFound(string errorKey)
    {
        return errorKey + " is not found";
    }

    public static string getGeneratedCode(string TableKey)
    {
        string CodeId = TableKey + Guid.NewGuid().ToString("N").Substring(0, 17);
        return CodeId;
    }

    public static string GeneratePassword(PasswordOptions options)
    {
        int length = options.RequiredLength;

        bool nonAlphanumeric = options.RequireNonAlphanumeric;
        bool digit = options.RequireDigit;
        bool lowercase = options.RequireLowercase;
        bool uppercase = options.RequireUppercase;

        StringBuilder password = new StringBuilder();
        Random random = new Random();

        while (password.Length < length)
        {
            char c = (char)random.Next(32, 126);

            password.Append(c);

            if (char.IsDigit(c))
                digit = false;
            else if (char.IsLower(c))
                lowercase = false;
            else if (char.IsUpper(c))
                uppercase = false;
            else if (!char.IsLetterOrDigit(c))
                nonAlphanumeric = false;
        }

        if (nonAlphanumeric)
            password.Append((char)random.Next(33, 48));
        if (digit)
            password.Append((char)random.Next(48, 58));
        if (lowercase)
            password.Append((char)random.Next(97, 123));
        if (uppercase)
            password.Append((char)random.Next(65, 91));

        return password.ToString() + DateTime.Now.Ticks.ToString().Substring(0, 10);
    }

    public static string throwExeption(string errorKey)
    {
        throw new Exception(errorKey + " is not found");
    }

    public string getResponseFailed(string errorKey)
    {
        return $"Failed to Reteive {errorKey}";
    }

    public string getResponseAlreadyExist(string errorKey)
    {
        return $"{errorKey} is already exists";
    }

    public int TimeZone = 3;

    public static Dictionary<string, TValue> ConvertObjectToDictionary<TValue>(object obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json);
        return dictionary;
    }

    public static string GetResponseGenericSuccessFromSpWithPaging(string response)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                return SerializeErrorResponse("Empty response");
            }

            var parsedResponse = JObject.Parse(response);
            var pagedResult = ExtractPagedResult(parsedResponse);

            // Return null result if no data found
            if (pagedResult?.List == null || pagedResult.List.Count == 0)
            {
                pagedResult = null;
            }

            var successResponse = ApiResponse<PaginatedResult<Dictionary<string, object>>>.Success(pagedResult);
            return JsonConvert.SerializeObject(successResponse);
        }
        catch (Exception ex)
        {
            return SerializeErrorResponse($"Failed to parse result: {ex.Message}");
        }
    }

    public static ApiResponse<PaginatedResult<Dictionary<string, object>>> GetGenericResponseFromSpWithPaging(
        string response
    )
    {
        try
        {
            if (string.IsNullOrWhiteSpace(response))
                throw new InvalidOperationException("Empty response");

            var parsedResponse = JObject.Parse(response);
            var pagedResult = ExtractPagedResult(parsedResponse);

            return ApiResponse<PaginatedResult<Dictionary<string, object>>>.Success(pagedResult);
        }
        catch (InvalidOperationException ex)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(ErrorMessages.Stored_ExternalError, ex);
        }
    }

    private static PaginatedResult<Dictionary<string, object>> ExtractPagedResult(JObject parsedResponse)
    {
        return new PaginatedResult<Dictionary<string, object>>
        {
            List = ExtractList(parsedResponse["item1"]),
            PaginationInfo = ExtractPagingInfo(parsedResponse["item2"]),
        };
    }

    private static List<Dictionary<string, object>> ExtractList(JToken listToken)
    {
        return listToken?.Type != JTokenType.Null
            ? listToken.ToObject<List<Dictionary<string, object>>>()
            : new List<Dictionary<string, object>>();
    }

    private static PagingInfo ExtractPagingInfo(JToken pagingToken)
    {
        if (pagingToken?.Type == JTokenType.Null)
            return null;

        return pagingToken.Type == JTokenType.Array
            ? pagingToken.ToObject<List<PagingInfo>>()?.FirstOrDefault()
            : pagingToken.ToObject<PagingInfo>();
    }

    private static string SerializeErrorResponse(string message)
    {
        var errorResponse = ApiResponse<PaginatedResult<JObject>>.Fail(message);
        return JsonConvert.SerializeObject(errorResponse);
    }

    public static string GetResponseGenericSuccessFromSpReturnOne(string response)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                return SerializeErrorResponse("Empty response");
            }

            var parsedResponse = JObject.Parse(response);
            var list = ExtractListFromItem1(parsedResponse);

            var pagedResult = new PaginatedResult<JObject> { List = list };
            var successResponse = ApiResponse<PaginatedResult<JObject>>.Success(pagedResult);

            return JsonConvert.SerializeObject(successResponse, GetJsonSerializerSettings());
        }
        catch (Exception ex)
        {
            return SerializeErrorResponse($"Failed to parse result: {ex.Message}");
        }
    }

    private static List<JObject> ExtractListFromItem1(JObject parsedResponse)
    {
        var listToken = parsedResponse["item1"];

        if (listToken?.Type == JTokenType.Null)
        {
            throw new InvalidOperationException("Missing 'item1' in response.");
        }

        return listToken.ToObject<List<JObject>>();
    }

    private static JsonSerializerSettings GetJsonSerializerSettings()
    {
        return new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
    }

    public static HashSet<int> InternalStatuses => new HashSet<int>()
    {
        (int)ApplicationStatusEnum.PendingRequestSelection,
        (int)ApplicationStatusEnum.AwaitingResponsibleDecision,
        (int)ApplicationStatusEnum.AwaitingManagerDecision,
        (int)ApplicationStatusEnum.AwaitingGeneralManagerDecision,
        (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements,
        (int)ApplicationStatusEnum.AwaitingModification,
        (int)ApplicationStatusEnum.ReturnedAfterModification
    };
}
