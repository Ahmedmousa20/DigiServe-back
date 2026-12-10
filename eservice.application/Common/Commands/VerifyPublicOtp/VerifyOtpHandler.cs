using System.Data;
using core.Entities.Setting;
using Core.Exceptions;
using infra.Repository.Modules.Authentication.User;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;
using services.Common.Commands.VerifyPublicOtp;
using services.Configurations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Common.Commands.VerifyOtp;

internal sealed class VerifyPublicOtpHandler(
    IUserRepository userRepository,
    IGenericRepository<Otp> otpRepository,
    IUnitOfWork unitOfWork,
    IOptions<OTPConfiguration> otpConfigurationOptions
) : IRequestHandler<VerifyPublicOtpCommand>
{
    public async Task Handle(VerifyPublicOtpCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var otp =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await otpRepository.FindByConditionAsync(
                    x =>
                        x.Code == request.Model.Otp
                        && x.Email == request.Model.Email
                        && !x.Used
                        && x.OtpType == request.Model.OtpType,
                    cancellationToken
                )
                : await otpRepository.FindByConditionAsync(
                    x =>
                        x.Code == request.Model.Otp
                        && x.Phone == request.Model.Phone
                        && !x.Used
                        && x.OtpType == request.Model.OtpType,
                    cancellationToken
                );

        if (otp is null)
            throw new BusinessValidationException(ErrorMessages.OTP_NOT_VALID);

        if (DateTime.UtcNow > otp.CreationDate.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds))
            throw new BusinessValidationException(ErrorMessages.OTP_NOT_VALID);

        otp.Used = true;
        otpRepository.Update(otp);

        var user =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await userRepository.GetByEmailForSendOtpAsync(request.Model.Email, cancellationToken)
                : await userRepository.GetByPhoneForSendOtpAsync(request.Model.Phone, cancellationToken);

        if (user != null && request.Model.OtpType == OTP_TYPE.PHONE)
        {
            user.Profile.IsPhoneVerified = true;
            user.PhoneNumberConfirmed = true;
            userRepository.Update(user);
        }

        if (user != null && request.Model.OtpType == OTP_TYPE.EMAIL)
        {
            user.Profile.IsEmailVerified = true;
            user.EmailConfirmed = true;
            userRepository.Update(user);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
