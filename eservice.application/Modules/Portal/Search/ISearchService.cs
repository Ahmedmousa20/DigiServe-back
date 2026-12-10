using Core.FilterParamsModels;
using core.Models.Search;

namespace Services.Admin.Lookup;

public interface ISearchService
{
    string GetGlobalSearchWithPaging(
        PagingAndSortingParams pagingAndSortingParams,
        SearchModel model
    );
}
