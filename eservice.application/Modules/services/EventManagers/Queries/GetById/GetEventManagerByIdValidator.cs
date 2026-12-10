using FluentValidation;
using infra.Repository.Modules.Services.EventManagers;
using Services.Error;

namespace services.Modules.services.EventManagers.Queries.GetById;

public sealed class GetEventManagerByIdValidator : AbstractValidator<GetEventManagerByIdQuery>
{
    public GetEventManagerByIdValidator(IEventManagerRepository eventManagerRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await eventManagerRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.EVENT_MANAGER_NOT_EXIST);
    }
}
