namespace api.Controllers.Modules.Portal.Search;

public class SearchController(ISearchService searchService) : ControllerBase
{
    private readonly ISearchService _searchService = searchService;

    //[HttpPost]
    //[Route("api/GetGlobalSearchWithPaging/GetWithPaging")]
    //public virtual IActionResult GetGlobalSearchWithPaging(
    //    [FromQuery] PagingAndSortingParams pagingAndSortingParams,
    //    [FromBody] SearchModel model
    //)
    //{
    //    var resultJson = Services.Constants.GetResponseGenericSuccessFromSpWithPaging(
    //        _searchService.GetGlobalSearchWithPaging(pagingAndSortingParams, model)
    //    );
    //    // Instead of parsing into JsonElement, deserialize into object
    //    var dataObject = JsonSerializer.Deserialize<object>(resultJson);
    //    var responseData = new ApiResponse((int)StatusCodeValue.Success, data: dataObject);
    //    return Ok(responseData);
    //}
}
