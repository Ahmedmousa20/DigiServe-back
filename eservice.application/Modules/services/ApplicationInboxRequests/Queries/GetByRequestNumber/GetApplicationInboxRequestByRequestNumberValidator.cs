using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumber;

public sealed class GetApplicationInboxRequestByRequestNumberValidator
    : AbstractValidator<GetApplicationInboxRequestByRequestNumberQuery>
{
    public GetApplicationInboxRequestByRequestNumberValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.RequestNumber)
            .NotNull()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED)
            .NotEmpty()
            .WithMessage(ErrorMessages.REQUEST_NUMBER_IS_REQUIRED);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await applicationInboxRequestRepository.AnyAsync(
                        x => x.RequestNumber == req.RequestNumber,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.REQUEST_NUMBER_NOT_EXIST);
    }
}
