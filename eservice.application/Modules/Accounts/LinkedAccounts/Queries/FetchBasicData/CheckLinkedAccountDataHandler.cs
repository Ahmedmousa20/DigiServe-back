using AutoMapper;
using Core.Models.Login;
using core.Models.Orders;
using eservice.integration.SaudiMinistryCommerce.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.FetchBasicData;

internal sealed class CheckLinkedAccountDataHandler(
    ISaudiMinistryCommerceService saudiMinistryCommerceService,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<CheckLinkedAccountDataQuery, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(CheckLinkedAccountDataQuery request, CancellationToken cancellationToken)
    {
        var response = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
            request.UnionNumber,
            cancellationToken
        );
        var userProfile = await userProfileRepository.LoadUserProfileAsync(userContext.UserId.Value, cancellationToken);
        var model = mapper.Map<UserProfileModel>(userProfile);
        var linkedAccount = new LinkedAccountModel()
        {
            Name = userProfile.FullNameEn,
            NameAr = userProfile.FullNameAr,
            Email = userProfile.Email,
            PhoneNumber = userProfile.PhoneNumber,
            Company = response.Data.MapToLinkedAccountModel(userProfile.User),
        };
        model.LinkedAccount = linkedAccount;
        model.LinkedAccounts.Add(linkedAccount);

        return model;
    }
}
