using core.Models.Auth;
using MediatR;

namespace services.Common.Commands.VerifyPublicOtp;

public sealed record VerifyPublicOtpCommand(VerifyPublicOtpModel Model) : IRequest;
