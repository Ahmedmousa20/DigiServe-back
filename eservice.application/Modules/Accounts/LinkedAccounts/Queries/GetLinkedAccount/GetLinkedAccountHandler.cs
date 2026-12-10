using AutoMapper;
using core.Models.Accounts.Profiles;
using core.Models.Orders;
using core.Models.Payments;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.AccountPrices;
using infra.Repository.Modules.Services.ReplyMessages;
using infra.UserContext;
using MediatR;
using services.Extensions;
using static core.Enum.Enum;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccount;

public class GetLinkedAccountHandler(
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IInvoiceRepository invoiceRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper,
    IReplyMessageRepository replyMessageRepository,
    IServiceRepository serviceRepository,
    IAccountPriceRepository accountPriceRepository
) : IRequestHandler<GetLinkedAccountQuery, LinkedAccountModel>
{
    public async Task<LinkedAccountModel> Handle(GetLinkedAccountQuery request, CancellationToken cancellationToken)
    {
        var linkedAccount = await linkedAccountRepository.LoadLinkedAccountByUserIdAsync(
            request.LinkedAccountId,
            cancellationToken
        );

        var model = mapper.Map<LinkedAccountModel>(linkedAccount);

        if (linkedAccount.RequestId.HasValue())
        {
            var invoice = await invoiceRepository.GetLastInvoiceByRequestIdAsync(
                linkedAccount.RequestId,
                cancellationToken
            );

            model.Invoice = mapper.Map<InvoiceModel>(invoice);
        }

        // Governmental organizations are linked without an invoice, so they have no registration fee
        if (linkedAccount.EntityTypeId != (int)EntityTypesEnum.GovernmentalOrganization)
        {
            var accountPrice = await accountPriceRepository.FindByConditionAsync(
                x => x.FkEntityTypeId == linkedAccount.EntityTypeId,
                cancellationToken
            );
            model.RegistrationFee = accountPrice?.Price is not null ? Convert.ToDecimal(accountPrice.Price) : 0;
        }
        await replyMessageRepository
            .GetLastReplyMessage(linkedAccount.RequestId)
            .ContinueWith(
                t =>
                {
                    if (t.Result is not null)
                    {
                        model.CancelLinkedAccountNote = t.Result.ExternalMessage;
                    }
                },
                cancellationToken
            );

        var services = await serviceRepository.GetAvailableServicesByEntityTypeId(
            linkedAccount.EntityTypeId,
            cancellationToken
        );
        model.AvailableServices = mapper.Map<List<AvailableServiceData>>(services);
        return model;
    }
}
