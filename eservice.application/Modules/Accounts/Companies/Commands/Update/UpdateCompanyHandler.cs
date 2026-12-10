using AutoMapper;
using core.Models.Orders;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Comapanies;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.Companies.Commands.Update;

internal sealed class UpdateCompanyHandler(
    ICompanyRepository companyRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<UpdateCompanyCommand, ApiResponse<CompanyModel>>
{
    public async Task<ApiResponse<CompanyModel>> Handle(
        UpdateCompanyCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var company = await companyRepository.FindByConditionAsync(
            x => x.LinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        var companyId = company.Id;
        var linkedAccountId = company.LinkedAccountId;

        mapper.Map(request.Model, company);

        // Preserve EF keys: the model carries its own Id which must not overwrite the tracked entity's key.
        company.Id = companyId;
        company.LinkedAccountId = linkedAccountId;

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        companyRepository.Update(company);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<CompanyModel>.Success(mapper.Map<CompanyModel>(company));
    }
}
