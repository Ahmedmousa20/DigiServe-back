using core.Models.Setting;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.Setting.SystemSetting.GetByTypeId
{
    public class GetSystemSettingsByTypeIdQueryHandler
        : IRequestHandler<GetSystemSettingsByTypeIdQuery, List<SystemSettingModel>>
    {
        private readonly Lazy<ApplicationDBContext> _context;

        public GetSystemSettingsByTypeIdQueryHandler(Lazy<ApplicationDBContext> context)
        {
            _context = context;
        }

        public async Task<List<SystemSettingModel>> Handle(
            GetSystemSettingsByTypeIdQuery request,
            CancellationToken cancellationToken
        )
        {
            return await _context
                .Value.SystemSettings.Where(x => x.TypeId == request.TypeId)
                .Select(x => new SystemSettingModel
                {
                    Id = x.Id,
                    TypeId = (int)x.TypeId,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Value = x.Value,
                    Key = x.Key,
                })
                .ToListAsync(cancellationToken);
        }
    }
}
