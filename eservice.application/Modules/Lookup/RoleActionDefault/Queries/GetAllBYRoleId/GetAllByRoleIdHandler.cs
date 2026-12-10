using AutoMapper;
using Core.Entities.Admin.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Lookup.Queries.GetAllBYRoleId;

internal sealed class GetAllByRoleIdHandler(
    IGenericRepository<RoleActionDefault> roleActionDefaultRepository,
    IMapper mapper
) : IRequestHandler<GetAllByRoleIdQuery, IEnumerable<RoleActionDefaultModel>>
{
    public async Task<IEnumerable<RoleActionDefaultModel>> Handle(
        GetAllByRoleIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var entities = await roleActionDefaultRepository.FindByConditionAsync(r =>
            r.FkRoleId == request.RoleId
        );
        return mapper.Map<IEnumerable<RoleActionDefaultModel>>(entities);
    }
}
