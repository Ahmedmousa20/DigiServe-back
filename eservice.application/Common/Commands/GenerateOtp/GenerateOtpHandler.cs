using System.Data;
using AutoMapper;
using Core.Entities.Auth;
using Core.Exceptions;
using core.Models.Setting;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Setting;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using services.Configurations;
using Services.Email;
using Services.Error;
using Services.Helper;
using services.Templates;
using static core.Enum.Enum;

namespace services.Common.Commands.GenerateOtp;

public sealed class GenerateOtpHandler(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IMailTemplateRepositiory mailTemplateRepositiory,
    IMapper mapper,
    IEmailService emailService,
    IOptions<OTPConfiguration> otpConfigurationOptions,
    IHttpContextAccessor _httpContextAccessor,
    ISMSService sMSService
) : IRequestHandler<GenerateOtpCommand>
{
    public async Task Handle(GenerateOtpCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var user =
            request.OtpSendRequest.OtpType == OTP_TYPE.EMAIL
                ? await userRepository.GetByEmailForSendOtpAsync(request.OtpSendRequest.Email, cancellationToken)
                : await userRepository.GetByPhoneForSendOtpAsync(request.OtpSendRequest.Phone, cancellationToken);
        if (user is null && request.OtpSendRequest.OtpType == OTP_TYPE.EMAIL)
            throw new ExternalServiceException(ErrorMessages.EMAIL_NOT_EXIST);
        if (user is null && request.OtpSendRequest.OtpType == OTP_TYPE.PHONE)
            throw new ExternalServiceException(ErrorMessages.PHONE_NOT_EXIST);
        var userProfile = await userProfileRepository.LoadUserProfileAsync(user.Id);
        if (user.Security == null)
        {
            user.Security = new UserSecurity
            {
                Otp = "",
                LastOtpDate = DateTime.UtcNow,
                OtpVerified = false,
                ForgetPasswordCount = 0,
                IPAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
            };
        }
        user.Security.Otp = OTP.Generate();
        user.Security.LastOtpDate = DateTime.UtcNow;
        user.Security.OtpVerified = false;
        user.Security.ForgetPasswordCount++;
        userRepository.Update(user);

        var mail = await mailTemplateRepositiory.GetByTypeAsync((int)MESSAGE_TYPE.CHANGE_PASSWORD, cancellationToken);
        var mailModel = mapper.Map<MailTemplateModel>(mail);
        mailModel = configMailTemplate(mailModel, userProfile);
        if (request.OtpSendRequest.OtpType == OTP_TYPE.EMAIL)
        {
            await emailService.Send(
                user.Email,
                "Otp",
                EmailTemplates.BuildDefaultEmailTemplate(mailModel, user.Security.Otp)
            );
        }
        else
        {
            await sMSService.SendAsync(user.PhoneNumber, mailModel.Description);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private MailTemplateModel configMailTemplate(MailTemplateModel template, UserProfile profile)
    {
        template.Description = template.Description.Replace("@USER_NAME", profile.FullNameEn);
        template.DescriptionAr = template.DescriptionAr.Replace("@USER_NAME", profile.FullNameAr);
        return template;
    }
}
