using Core.Models.Generic;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Generic;

namespace WebApi.Controllers.GenericBase;

[ApiController]
[Route("api/[controller]")]
public class GenericBaseController<TEntity, TDto, TService, TFilter> : ControllerBase
    where TEntity : class
    where TDto : class
    where TFilter : BaseFilterParams
    where TService : IGenericService<TEntity, TDto, IGenericRepository<TEntity>, TFilter>
{
    private readonly TService _service;
    private readonly IMapper _mapper;
    private readonly ApplicationDBContext? _context;

    public GenericBaseController(TService service, ApplicationDBContext? context = null, IMapper mapper = null)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _context = context;
        _mapper = mapper;
    }

    //[HttpPost]
    //[Route("GetWithPaging")]
    //public virtual IActionResult GetWithPaging([FromQuery] PagingAndSortingParams pagingAndSortingParams, [FromBody] TFilter model)
    //{
    //    var resultJson = Constants.GetResponseGenericSuccessFromSpWithPaging(
    //        _service.GetAllWithPaging(pagingAndSortingParams, model)
    //    );
    //    // Instead of parsing into JsonElement, deserialize into object
    //    var dataObject = JsonSerializer.Deserialize<object>(resultJson);
    //    var responseData = new ApiResponse((int)StatusCodeValue.Success, data: dataObject);
    //    return Ok(responseData);
    //}
    [HttpPost]
    [Route("GetWithPagingSP")]
    public virtual IActionResult GetWithPaging(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] TFilter model
    )
    {
        var response = _service.GetAllWithPaging(pagingAndSortingParams, model);
        var apiResponse = Constants.GetGenericResponseFromSpWithPaging(response);
        return Ok(apiResponse);
    }

    [HttpPost]
    [Route("GetWithPaging")]
    public virtual async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] TFilter model
    )
    {
        var result = await _service.GetAllWithPagingAsync(pagingAndSortingParams, model);
        var apiResponse = ApiResponse<PaginatedResult<TDto>>.Success(result);
        return Ok(apiResponse);
    }

    [HttpPost]
    [Route("GetAllWithByIdsSplitedbyComma")]
    public virtual IActionResult GetAllWithByIdsSplitedbyComma([FromBody] TFilter model)
    {
        var response = _service.GetAllWithByIdsSplitedbyComma(model);
        var apiResponse = Constants.GetGenericResponseFromSpWithPaging(response);
        return Ok(apiResponse);
    }

    [HttpGet("lookup")]
    public virtual async Task<ActionResult<IEnumerable<BaseLookupModel>>> GetAsLookup()
    {
        var result = await _service.GetAllAsLookupAsync();
        var apiResponse = ApiResponse<IEnumerable<BaseLookupModel>>.Success(result);
        return Ok(apiResponse);
    }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TDto>>> Get()
    {
        var dtos = await _service.GetAllAsync();
        var response = new ApiResponse((int)StatusCodeValue.Success, data: dtos);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> Get(string id)
    {
        if (!int.TryParse(id, out var result))
        {
            return BadRequest(new ApiResponse((int)StatusCodeValue.Bad_Request, "Invalid ID format"));
        }
        var dto = await _service.GetByIdAsync(result);
        if (dto == null)
        {
            var errorResponse = new ApiResponse((int)StatusCodeValue.Not_Found, "Item not found");
            return StatusCode((int)StatusCodeValue.Not_Found, errorResponse);
        }

        var response = new ApiResponse((int)StatusCodeValue.Success, data: dto);
        return Ok(response);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Post([FromBody] TDto dto)
    {
        if (dto == null)
        {
            //return BadRequest("DTO cannot be null");
            var errorResponse = new ApiResponse((int)StatusCodeValue.Not_Found, "DTO cannot be null");
            return StatusCode((int)StatusCodeValue.Not_Found, errorResponse);
        }
        var createdDto = await _service.AddAsync(dto);
        var response = new ApiResponse((int)StatusCodeValue.Success, data: createdDto);
        return Ok(response);
    }

    [HttpPut]
    public virtual async Task<IActionResult> Put([FromBody] TDto dto)
    {
        if (dto == default)
        {
            return BadRequest();
        }
        var updatedDto = await _service.UpdateAsync(dto);
        var response = new ApiResponse((int)StatusCodeValue.Success, data: updatedDto);
        if (updatedDto == null)
        {
            return NotFound();
        }
        return Ok(response);
    }

    internal async Task GetSubServiceByIdIncludedSubServiceSteps(int id)
    {
        throw new NotImplementedException();
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    public virtual async Task<ApiResponse> GetActiveAsync(bool? isActive = true)
    {
        var dbSet = _context?.Set<TEntity>();
        var query = dbSet?.AsQueryable();

        if (isActive.HasValue)
        {
            query = query?.Where(entity => (bool)EF.Property<object>(entity, "IsActive") == isActive.Value);
        }

        List<TEntity> entities = query != null ? await query.ToListAsync() : new List<TEntity>();

        if (_mapper == null)
            throw new InvalidOperationException("AutoMapper is not injected properly.");

        var dtoList = _mapper.Map<IEnumerable<TDto>>(entities);

        return new ApiResponse((int)StatusCodeValue.Success, data: dtoList);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}
