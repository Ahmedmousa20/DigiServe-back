using FluentValidation;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Services.Error;
using services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountUserProfile;

namespace services.Validation.Orders.LinkedAccount;

internal class GetLinkedAccountUserProfileValidator : AbstractValidator<GetLinkedAccountUserProfileQuery>
{
    public GetLinkedAccountUserProfileValidator(
        IUserRepository userRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        //RuleFor(x => x).Must(x => x.UserId.IsValidGuid()).WithMessage(ErrorMessages.USER_ID_NOT_VALID);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await linkedAccountRepository.AnyAsync(x => x.Id == req.LinkedAccountUserProfileId, ct);
                }
            )
            .WithMessage(ErrorMessages.LINKED_ACCOUNT_NOT_REGISTERD);
    }
}
