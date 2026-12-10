using core.Models.Services.Cancellation.ReadModels;
using MediatR;

namespace services.Modules.services.Cancellation.Queries.GetEmployeeCancelRequest;

public record GetEmployeeCancellationRequestQuery(string RequestNumber, int ServiceId)
    : IRequest<EmployeeCancellationReadModel>;
