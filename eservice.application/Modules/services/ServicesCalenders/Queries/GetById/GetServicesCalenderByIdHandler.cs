using AutoMapper;
using core.Entities.Services;
using Core.Exceptions;
using core.Models.Services;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;

namespace services.Modules.services.ServicesCalenders.Queries.GetById;

public sealed class GetServicesCalenderByIdHandler(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IMapper mapper
) : IRequestHandler<GetServicesCalenderByIdQuery, ServicesCalenderModel>
{
    public async Task<ServicesCalenderModel> Handle(
        GetServicesCalenderByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        if (request.Id <= 0)
            throw new BusinessValidationException(ErrorMessages.InvalidId);

        var servicesCalender =
            await servicesCalenderRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.NotFound);

        return mapper.Map<ServicesCalenderModel>(servicesCalender);
    }
}
