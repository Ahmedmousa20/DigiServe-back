using AutoMapper;
using Core.Models.Admin.Lookup;
using infra.Repository.Modules.Lookup;
using MediatR;

namespace services.Modules.Lookup.Status.Queries.GetFirstRecord;

public class GetFirstStatusHandler(IStatusRepository statusRepository, IMapper mapper)
    : IRequestHandler<GetFirstStatusQuery, StatusModel>
{
    public async Task<StatusModel> Handle(
        GetFirstStatusQuery request,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetFirstRecordAsync(cancellationToken);
        return mapper.Map<StatusModel>(status);
    }
}
