using System.Data;
using Core.Exceptions;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Common.Commands.VerifyOtp;

internal sealed class VerifyOtpHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IOptions<OTPConfiguration> otpConfigurationOptions
) : IRequestHandler<VerifyOtpCommand>
{
    public async Task Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var user =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await userRepository.GetByEmailForSendOtpAsync(request.Model.Email, cancellationToken)
                : await userRepository.GetByPhoneForSendOtpAsync(request.Model.Phone, cancellationToken);

        if (user is null)
            throw new BusinessValidationException(
                request.Model.OtpType == OTP_TYPE.EMAIL ? ErrorMessages.EMAIL_NOT_EXIST : ErrorMessages.PHONE_NOT_EXIST
            );

        // Checked here because the pipeline ValidationBehavior is a no-op, so VerifyOtpValidator
        // never runs — without this, any code would mark the account as verified.
        if (
            user.Security == null
            || string.IsNullOrEmpty(user.Security.Otp)
            || user.Security.Otp != request.Model.Otp
            || !user.Security.LastOtpDate.HasValue
            || DateTime.UtcNow
                > user.Security.LastOtpDate.Value.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds)
        )
            throw new BusinessValidationException(ErrorMessages.OTP_NOT_VALID);

        if (request.Model.MessageType == MESSAGE_TYPE.VERIFY_EMAIL)
            user.Profile.IsEmailVerified = true;
        if (request.Model.MessageType == MESSAGE_TYPE.VERIFY_PHONENUMBER)
            user.Profile.IsPhoneVerified = true;
        user.Security.OtpVerified = true;

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
