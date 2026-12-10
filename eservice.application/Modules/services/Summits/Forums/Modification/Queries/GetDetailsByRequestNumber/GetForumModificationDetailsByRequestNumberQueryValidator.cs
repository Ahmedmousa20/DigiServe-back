using FluentValidation;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using core.Entities.Services.Summit.Forums.Modification;

namespace services.Modules.services.Summits.Forums.Modification.Queries.GetDetailsByRequestNumber;

internal class GetForumModificationDetailsByRequestNumberQueryValidator
    : AbstractValidator<GetForumModificationDetailsByRequestNumberQuery>
{
    public GetForumModificationDetailsByRequestNumberQueryValidator(ApplicationDBContext context)
    {
        RuleFor(x => x.requestNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .MustAsync(
                async (requestNumber, ct) =>
                    await context
                        .Set<ForumModification>()
                        .AsNoTracking()
                        .AnyAsync(m => m.RequestNumber == requestNumber, ct)
            )
            .WithMessage(ErrorMessages.NotFound);
    }
}
