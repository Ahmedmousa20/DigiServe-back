using core.FilterParamsModels.Accounts.ExternalAccountData;
using core.Models.Accounts.ExternalAccountData;
using services.Modules.Accounts.ExternalAccountData.Commands.UpdateExternalAccountData;
using services.Modules.Accounts.ExternalAccountData.Queries.GetExternalAccountData;

namespace api.Controllers.Modules.Accounts;

// Staff search and correction of external users' account data. Every update is written to the
// generic audit log together with its supporting attachment.
[ApiController]
[Route("api/external-account-data")]
[Authorize(Roles = UserRoles.Internal.UpdateAccountsDataUser)]
public class ExternalAccountDataController(IMediator mediator) : ControllerBase
{
    [HttpPost("paging")]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] ExternalAccountDataFilterParams? model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await mediator.Send(
            new GetExternalAccountDataQuery(pagingAndSortingParams, model ?? new ExternalAccountDataFilterParams()),
            cancellationToken
        );
        return Ok(ApiResponse<PaginatedResult<ExternalAccountDataModel>>.Success(result));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAsync(
        [Required] [FromBody] UpdateExternalAccountDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await mediator.Send(new UpdateExternalAccountDataCommand(model), cancellationToken);
        return Ok(ApiResponse<ExternalAccountDataModel>.Success(result));
    }
}
