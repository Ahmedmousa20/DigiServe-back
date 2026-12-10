using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;
using AccompanyingCommercialModification = core.Entities.Services.Summit.AccompanyingCommercials.Modification.AccompanyingCommercialModification;

namespace services.Modules.services.Exhbition.Commercials.Modification.Queries.GetById;

public class GetAccompanyingCommercialModificationDetailsByRequestNumberQueryValidator
    : AbstractValidator<GetAccompanyingCommercialModificationByRequestNumberQuery>
{
    public GetAccompanyingCommercialModificationDetailsByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<AccompanyingCommercialModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
