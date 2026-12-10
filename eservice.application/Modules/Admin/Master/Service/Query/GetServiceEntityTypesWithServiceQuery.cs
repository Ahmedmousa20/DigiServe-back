using core.Models.Admin.Master;
using MediatR;

public record GetServiceEntityTypesWithServiceByEntityTypeIdQuery(int EntityTypeId)
    : IRequest<List<ServiceEntityTypeModel>>;
