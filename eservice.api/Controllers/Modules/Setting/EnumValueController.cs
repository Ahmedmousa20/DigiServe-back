namespace api.Controllers.Modules.Setting;

[Route("api/[controller]")]
[ApiController]
public class EnumValueController : ControllerBase
{
    private readonly IEnumValueService _enumvalue;

    public EnumValueController(IEnumValueService enumvalue)
    {
        _enumvalue = enumvalue;
    }

    [HttpGet("nationalities")]
    public async Task<ActionResult<List<CustomizedEnumValueModel>>> GetAllNationality()
    {
        var nationalities = await _enumvalue.GetAllNationality();

        if (nationalities == null || !nationalities.Any())
        {
            return NotFound("No nationalities found.");
        }

        var nationalityDtos = nationalities
            .Select(n => new CustomizedEnumValueModel
            {
                Id = n.Id,
                Name = n.Name,
                NameAr = n.NameAr,
            })
            .ToList();
        var response = new ApiResponse((int)StatusCodeValue.Success, data: nationalityDtos);
        return Ok(response);
    }

    [HttpGet("GetAllGlopalLockup")]
    public async Task<ActionResult<List<CustomizedEnumValueModel>>> GetAllGlopalLockup(int kind)
    {
        var glopal = await _enumvalue.GetAllGlopalLockup(kind);
        var Dto = glopal
            .Select(n => new CustomizedEnumValueModel
            {
                Id = n.Id,
                Name = n.Name,
                NameAr = n.NameAr,
            })
            .ToList();

        var response = new ApiResponse((int)StatusCodeValue.Success, data: Dto);

        return Ok(response);
    }
}
