using AutoMapper;
using core.Models.services;
using infra.Repository.Modules.Services.EventManagers;
using MediatR;

namespace services.Modules.services.EventManagers.Queries.GetById;

internal sealed class GetEventManagerByIdHandler(IMapper mapper, IEventManagerRepository eventManagerRepository)
    : IRequestHandler<GetEventManagerByIdQuery, EventManagerModel>
{
    public async Task<EventManagerModel> Handle(GetEventManagerByIdQuery request, CancellationToken cancellationToken)
    {
        var eventManager = await eventManagerRepository.GetByIdForPreviewAsync(request.Id, cancellationToken);
        return mapper.Map<EventManagerModel>(eventManager);
    }
}
