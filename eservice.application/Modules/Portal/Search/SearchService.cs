using AutoMapper;
using Core.FilterParamsModels;
using core.Models.Search;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Services.Helper.ConnectionSP;

namespace Services.Admin.Lookup;

public class SearchService : ISearchService
{
    public SearchService(IMapper mapper) { }

    public string GetGlobalSearchWithPaging(
        PagingAndSortingParams pagingAndSortingParams,
        SearchModel model
    )
    {
        var Params = new Dictionary<string, object>();
        Params.Add("@PageNumber", pagingAndSortingParams.PageNumber);
        Params.Add("@PageSize", pagingAndSortingParams.PageSize);
        if (pagingAndSortingParams.OrderBy is not null)
            Params.Add("@OrderBy", pagingAndSortingParams.OrderBy);
        if (pagingAndSortingParams.SortDir is not null)
            Params.Add("@SortDir", pagingAndSortingParams.SortDir);
        if (model is not null)
        {
            var FilterParams = Constants.Constants.ConvertObjectToDictionary<object>(model);
            foreach (KeyValuePair<string, object> entry in FilterParams)
            {
                if (entry.Value is not null && entry.Key != "Schema")
                    Params.Add("@" + entry.Key, entry.Value);
            }
        }
        var result = ConnectionSP.ExcuteStoreProcedure($"Master-GetGlobalSearch", Params);
        return JsonConvert.SerializeObject(
            result,
            new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
            }
        );
    }
}
