using AutoMapper;
using core.Entities.Services;
using Core.Exceptions;
using core.Models.Services;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;

namespace services.Modules.services.ServicesCalenders.Queries.GetByRequestNumber;

public sealed class GetServicesCalenderByRequestNumberHandler(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IMapper mapper
) : IRequestHandler<GetServicesCalenderByRequestNumberQuery, IEnumerable<ServicesCalenderModel>>
{
    public async Task<IEnumerable<ServicesCalenderModel>> Handle(
        GetServicesCalenderByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new BusinessValidationException(ErrorMessages.InvalidInput);

        var servicesCalenders = await servicesCalenderRepository.FindByConditionAsync(x =>
            x.RequestNumber == request.RequestNumber
        );

        return mapper.Map<IEnumerable<ServicesCalenderModel>>(servicesCalenders);
    }
}
