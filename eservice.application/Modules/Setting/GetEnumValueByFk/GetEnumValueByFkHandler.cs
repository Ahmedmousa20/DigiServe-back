using AutoMapper;
using Core.Models.Setting;
using Infrastructure.Interfaces;
using MediatR;
using EnumValueTable = Core.Entities.Admin.Setting.EnumValue;

namespace services.Modules.Setting.GetEnumValueByFk;

public class GetEnumValueByFkHandler(IGenericRepository<EnumValueTable> genaricRepo, IMapper mapper)
    : IRequestHandler<GetEnumValueByFkQuery, IEnumerable<EnumValueModel>>
{
    public async Task<IEnumerable<EnumValueModel>> Handle(
        GetEnumValueByFkQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await (genaricRepo.FindByConditionAsync(e => e.FkEnumMainId == request.EnumMainFk));
        return mapper.Map<IEnumerable<EnumValueModel>>(data);
    }
}
