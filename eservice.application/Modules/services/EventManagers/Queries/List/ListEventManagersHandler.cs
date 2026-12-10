using AutoMapper;
using core.Models.services;
using infra.Repository.Modules.Services.EventManagers;
using infra.UserContext;
using MediatR;

namespace services.Modules.services.EventManagers.Queries.List;

public sealed record ListEventManagersHandler(
    IEventManagerRepository eventManagerRepository,
    IUserContext userContext,
    IMapper mapper
) : IRequestHandler<ListEventManagersQuery, IEnumerable<CreateOrUpdateEventManagerModel>>
{
    public async Task<IEnumerable<CreateOrUpdateEventManagerModel>> Handle(
        ListEventManagersQuery request,
        CancellationToken cancellationToken
    )
    {
        var eventManagers = await eventManagerRepository.FindByConditionAsync(x =>
            x.CreationUserId == userContext.ProfileId.Value
        );
        return mapper.Map<IEnumerable<CreateOrUpdateEventManagerModel>>(eventManagers);
    }
}
