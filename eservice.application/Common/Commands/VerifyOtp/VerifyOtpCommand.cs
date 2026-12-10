using core.Models.Auth;
using MediatR;

namespace services.Common.Commands.VerifyOtp;

public sealed record VerifyOtpCommand(OtpVerifyRequest Model) : IRequest;
