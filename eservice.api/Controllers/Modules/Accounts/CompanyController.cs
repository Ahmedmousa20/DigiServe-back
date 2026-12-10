using System.Net;
using core.Entities.Accounts.Comapanies;
using core.FilterParamsModels.Accounts.Companies;
using core.Models.Orders;
using services.Modules.Accounts.Companies.Commands.Update;
using services.Modules.Accounts.Companies.Queries.GetAll;
using services.Modules.Accounts.Companies.Queries.GetByRequestNumber;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/companies")]
public class CompanyController : GenericController<Company, CompanyModel, CompanyFilterParams>
{
    public CompanyController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    [HttpGet("list")]
    public async Task<IActionResult> ListActiveCompanies(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetAllActiveCompaniesQuery());
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [HttpGet("GetByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetCompanyByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        int linkedAccountId,
        [FromBody, Required] CompanyModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateCompanyCommand(linkedAccountId, model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
