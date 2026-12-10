using eservice.integration.SaudiMinistryCommerce.Service;
using FluentValidation;
using Services.Error;
using services.Modules.Accounts.LinkedAccount.Queries.FetchBasicData;

namespace services.Validation.Orders.LinkedAccount;

public sealed class CheckLinkedAccountDataValidator : AbstractValidator<CheckLinkedAccountDataQuery>
{
    public CheckLinkedAccountDataValidator(ISaudiMinistryCommerceService saudiMinistryCommerceService)
    {
        RuleFor(x => x.UnionNumber)
            .NotEmpty()
            .WithMessage(ErrorMessages.UNION_NUMBER_REQUIRED)
            .MaximumLength(10)
            .WithMessage(ErrorMessages.UNION_NUMBER_VIOLATE_MAX_LENGTH);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var commercialResponse = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
                        req.UnionNumber,
                        ct
                    );
                    return commercialResponse.Data is not null;
                }
            )
            .WithMessage(SaudiMinistryCommerceService.NO_DATA_AVILABLE_FOR_ID);
    }
}
