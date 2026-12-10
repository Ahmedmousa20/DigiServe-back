using System.Data;
using AutoMapper;
using core.Models.services;
using infra.Repository.Modules.Services.EventManagers;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.EventManagers.Commands.Update;

internal sealed class UpdateEventManagerHandler(
    IUnitOfWork unitOfWork,
    IEventManagerRepository eventManagerRepository,
    IMapper mapper
) : IRequestHandler<UpdateEventManagerCommand, EventManagerModel>
{
    public async Task<EventManagerModel> Handle(UpdateEventManagerCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var eventManager = await eventManagerRepository.FindByConditionAsync(
            x => x.Id == request.Model.Id,
            cancellationToken
        );

        mapper.Map(request.Model, eventManager);
        eventManagerRepository.Update(eventManager);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        eventManager = await eventManagerRepository.GetByIdForPreviewAsync(request.Model.Id, cancellationToken);
        return mapper.Map<EventManagerModel>(eventManager);
    }
}
