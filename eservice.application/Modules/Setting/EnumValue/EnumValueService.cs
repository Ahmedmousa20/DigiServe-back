using core.Models.Setting;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.Setting.EnumValue;

public class EnumValueService : IEnumValueService
{
    private readonly ApplicationDBContext _context;

    public EnumValueService(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<CustomizedEnumValueModel>> GetAllGlopalLockup(int Kind)
    {
        var result = await _context
            .EnumValues.Where(e => e.FkEnumMainId == Kind && e.IsActive)
            .Select(e => new CustomizedEnumValueModel
            {
                Id = e.Id,
                Name = e.Name,
                NameAr = e.NameAr,
            })
            .ToListAsync();

        return result;
    }

    public async Task<List<CustomizedEnumValueModel>> GetAllNationality()
    {
        var result = await _context
            .Nationality.Where(e => e.IsActive)
            .Select(e => new CustomizedEnumValueModel
            {
                Id = e.Id,
                Name = e.Name,
                NameAr = e.NameAr,
            })
            .ToListAsync();

        return result;
    }
}
