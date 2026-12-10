using core.Models.Auth;
using MediatR;

namespace services.Common.Commands.SendPublicOtp;

public sealed record SendPublicOtpCommand(SendPublicOtpModel Model) : IRequest;
