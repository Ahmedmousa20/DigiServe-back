using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Exhbition.Commercials.Modification.Queries.GetByRequestNumber;
using CommercialModification = core.Entities.Services.Exhibition.Commercials.Modification.CommercialModification;

namespace services.Modules.services.Summits.Conferences.Modification.Queries.GetDetailsByRequestNumber;

public class GetConferenceModificationDetailsByRequestNumberQueryValidator
    : AbstractValidator<GetCommercialModificationByRequestNumberQuery>
{
    public GetConferenceModificationDetailsByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<CommercialModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
