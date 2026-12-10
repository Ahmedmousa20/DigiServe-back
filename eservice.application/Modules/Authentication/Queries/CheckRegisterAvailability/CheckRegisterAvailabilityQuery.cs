using Core.Models.Auth.Register;
using MediatR;

namespace services.Modules.Authentication.Queries.CheckRegisterAvailability;

public sealed record CheckRegisterAvailabilityQuery(RegisterAvailabilityModel Model)
    : IRequest<RegisterAvailabilityResult>;
