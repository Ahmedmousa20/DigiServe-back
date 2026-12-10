using core.Models.Services;
using MediatR;

namespace services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;

public sealed record CreateServicesCalenderCommand(CreateServicesCalenderModel Model, bool transferToPortal = false)
    : IRequest<IEnumerable<ServicesCalenderModel>>;
