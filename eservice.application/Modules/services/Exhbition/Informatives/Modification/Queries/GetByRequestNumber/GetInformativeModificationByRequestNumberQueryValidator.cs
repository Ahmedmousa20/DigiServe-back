using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Exhbition.Informatives.Modification.Queries.GetByRequestNumber;

namespace services.Modules.services.Exhbition.Informatives.Modification.Queries.GetById;

public class GetInformativeModificationByRequestNumberQueryValidator
    : AbstractValidator<GetInformativeModificationByRequestNumberQuery>
{
    public GetInformativeModificationByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .InformativeModification.AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
