using AutoMapper;
using core.Entities.Auth;
using core.Models.Auth;
using Core.SharedModels.Response;
using eservice.integration.Nafath.Servcie;
using infra.Repository.Modules.Authentication.NafathCredentials;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Authentication.Commands.SendNafathCode;

internal sealed class SendNafathCodeHandler(
    INafathService nafathService,
    INafathCredentialRepository nafathCredentialRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<SendNafathCodeCommand, ApiResponse<NafathCredentialModel>>
{
    public async Task<ApiResponse<NafathCredentialModel>> Handle(
        SendNafathCodeCommand request,
        CancellationToken cancellationToken
    )
    {
        var nafathRespnse = await nafathService.SendCodeAsync(request.NationalId, cancellationToken);
        var nfathCredential = new NafathCredential()
        {
            NationalId = request.NationalId,
            Code = nafathRespnse.random,
            TransactionId = nafathRespnse.transId,
        };
        await nafathCredentialRepository.AddAsync(nfathCredential, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new() { Data = mapper.Map<NafathCredentialModel>(nfathCredential) };
    }
}
