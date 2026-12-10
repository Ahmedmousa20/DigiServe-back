using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;
using AccompanyingConsumptiveModification = core.Entities.Services.Summit.AccompanyingConsumptives.Modification.AccompanyingConsumptiveModification;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetDetailsByRequestNumber;

public class GetAccompanyingConsumptiveModificationDetailsByRequestNumberQueryValidator
    : AbstractValidator<GetAccompanyingConsumptiveModificationByRequestNumberQuery>
{
    public GetAccompanyingConsumptiveModificationDetailsByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<AccompanyingConsumptiveModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
