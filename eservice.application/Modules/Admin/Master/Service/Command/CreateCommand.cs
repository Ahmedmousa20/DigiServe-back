using core.Models.Admin.Master;
using MediatR;

namespace core.Features.Master.ServiceEntityTypes.Commands;

public record BulkCreateServiceEntityTypeCommand(
    List<ServiceEntityTypeModel> Models
) : IRequest<List<ServiceEntityTypeModel>>;
