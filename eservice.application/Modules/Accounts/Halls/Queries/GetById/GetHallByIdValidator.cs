using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using Services.Error;

namespace services.Modules.Accounts.Halls.Queries.GetById;

public sealed class GetHallByIdValidator : AbstractValidator<GetHallByIdQuery>
{
    public GetHallByIdValidator(IHallRepository hallRepository)
    {
        RuleFor(x => x.Id).NotEqual(0).WithMessage(ErrorMessages.HALL_ID_REQUIRED);
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await hallRepository.AnyAsync(x => x.Id == req.Id, ct);
                }
            )
            .WithMessage(ErrorMessages.HALL_NOT_EXIST);
    }
}
