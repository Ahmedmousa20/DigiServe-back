using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using FluentValidation;
using infra.Repository.Modules.Services.EventManagers;
using Infrastructure.Interfaces;
using services.Modules.services.EventManagers.Commands.Create;
using services.Modules.services.EventManagers.Queries.GetById;

namespace services.Modules.services.EventManagers.Commands.Update;

public sealed class UpdateEventManagerValidator : AbstractValidator<UpdateEventManagerCommand>
{
    public UpdateEventManagerValidator(
        IGenericRepository<LookUp> lookupRepository,
        IGenericRepository<EnumValue> enumValueRepository,
        IEventManagerRepository eventManagerRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new CreateEventManagerCommand(x.Model))
            .SetValidator(new CreateEventManagerValidator(lookupRepository, enumValueRepository));

        RuleFor(x => new GetEventManagerByIdQuery(x.Model.Id))
            .SetValidator(new GetEventManagerByIdValidator(eventManagerRepository));
    }
}
