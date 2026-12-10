using AutoMapper;
using core.Entities.Services;
using core.Models.services;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.EventManagers;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.EventManagers.Commands.Create;

internal sealed class CreateEventManagerHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    IMapper mapper,
    IEventManagerRepository eventManagerRepository,
    IUserProfileRepository userProfileRepository
) : IRequestHandler<CreateEventManagerCommand, EventManagerModel>
{
    public async Task<EventManagerModel> Handle(CreateEventManagerCommand request, CancellationToken cancellationToken)
    {
        var eventManager = mapper.Map<EventManager>(request.Model);
        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.FkUserId == userContext.UserId.Value,
            cancellationToken
        );
        eventManager.FKUserProfileId = userProfile.Id;
        await eventManagerRepository.AddAsync(eventManager);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<EventManagerModel>(eventManager);
    }
}
