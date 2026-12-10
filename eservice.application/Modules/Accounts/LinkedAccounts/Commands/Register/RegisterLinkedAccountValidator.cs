//using FluentValidation;
//using infra.Repository.Modules.Orders;
//using infra.UserContext;
//using Services.Error;
//using static core.Enum.Enum;

//namespace services.Modules.Accounts.LinkedAccounts.Commands.Register;

//public sealed class RegisterLinkedAccountValidator : AbstractValidator<RegisterLinkedAccountCommand>
//{
//    public RegisterLinkedAccountValidator(ILinkedAccountRepository linkedAccountRepository, IUserContext userContext)
//    {
//        ClassLevelCascadeMode = CascadeMode.Stop;
//        RuleLevelCascadeMode = CascadeMode.Stop;

//        RuleFor(x => x)
//            .MustAsync(async (req, ct) =>
//            {
//                var profileId = userContext.ProfileId.Value;
//                var companyTypeId = (int)EntityTypesEnum.Company;

//                var exists = await linkedAccountRepository.AnyAsync(
//                    x => x.CreationUserId == profileId &&
//                         x.EntityTypeId == companyTypeId
//                );

//                // Temporarily log or breakpoint here
//                Console.WriteLine($"ProfileId: {profileId}, Exists: {exists}");

//                return !exists;
//            })
//            .WithMessage(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);
//    }
//}
