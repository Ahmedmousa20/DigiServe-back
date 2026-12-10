using Core.Exceptions;
using Core.FilterParamsModels;
using Newtonsoft.Json;
using Services.Error;

namespace services.Utilities;

public static class StoredProcedureUtilies
{
    public static Dictionary<string, TValue> ConvertObjectToDictionary<TValue>(this object obj)
    {
        if (obj == null)
            return new Dictionary<string, TValue>();

        try
        {
            var json = JsonConvert.SerializeObject(obj);
            return JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json)
                ?? new Dictionary<string, TValue>();
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(ErrorMessages.SerializationError, ex);
        }
    }

    public static Dictionary<
        string,
        object
    > BuildStoredProcedureParametersForGetIdsSplited<TFilter>(this TFilter filter)
    {
        var parameters = new Dictionary<string, object> { };

        if (filter != null)
        {
            var filterParams = ConvertObjectToDictionary<object>(filter);
            foreach (var entry in filterParams)
            {
                if (entry.Value != null && entry.Key != "Schema")
                    parameters[$"@{entry.Key}"] = entry.Value;
            }
        }

        return parameters;
    }

    public static Dictionary<string, object> BuildStoredProcedureParameters<TFilter>(
        PagingAndSortingParams pagingParams,
        TFilter model
    )
    {
        var parameters = new Dictionary<string, object>
        {
            ["@PageNumber"] = pagingParams.PageNumber,
            ["@PageSize"] = pagingParams.PageSize,
        };

        if (!string.IsNullOrWhiteSpace(pagingParams.OrderBy))
            parameters["@OrderBy"] = pagingParams.OrderBy;

        if (!string.IsNullOrWhiteSpace(pagingParams.SortDir))
            parameters["@SortDir"] = pagingParams.SortDir;

        if (model != null)
        {
            var filterParams = ConvertObjectToDictionary<object>(model);
            foreach (var entry in filterParams)
            {
                if (entry.Value != null && entry.Key != "Schema")
                    parameters[$"@{entry.Key}"] = entry.Value;
            }
        }

        return parameters;
    }

    public static string BuildStoredProcedureName(string schema, string entityName)
    {
        var schemaPrefix = !string.IsNullOrWhiteSpace(schema) ? $"{schema}_" : "";
        return $"{schemaPrefix}{entityName}_GetAll{entityName}";
    }
}
