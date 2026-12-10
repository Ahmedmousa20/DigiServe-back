using core.Models.Auth;
using MediatR;

namespace services.Common.Commands.GenerateOtp;

public sealed record GenerateOtpCommand(OtpSendRequest OtpSendRequest) : IRequest;
