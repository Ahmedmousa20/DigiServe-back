using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using services.Modules.services.Summits.Seminars.Modification.Queries.GetByRequestNumber;
using SeminarModification = core.Entities.Services.Summit.Seminars.Modification.SeminarModification;

namespace services.Modules.services.Exhbition.Commercials.Modification.Queries.GetById;

public class GetSeminarModificationDetailsByRequestNumberQueryValidator
    : AbstractValidator<GetSeminarModificationByRequestNumberQuery>
{
    public GetSeminarModificationDetailsByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<SeminarModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
