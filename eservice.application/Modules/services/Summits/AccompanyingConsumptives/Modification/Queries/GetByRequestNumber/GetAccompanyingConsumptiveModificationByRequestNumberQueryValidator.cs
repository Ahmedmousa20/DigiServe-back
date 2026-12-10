using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;
using ConsumptiveModification = core.Entities.Services.Exhibition.Consumptives.Modification.ConsumptiveModification;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;

public class GetAccompanyingConsumptiveModificationByRequestNumberQueryValidator
    : AbstractValidator<GetConsumptiveModificationByRequestNumberQuery>
{
    public GetAccompanyingConsumptiveModificationByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<ConsumptiveModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
