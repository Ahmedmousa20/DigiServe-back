using System.Data;
using AutoMapper;
using Core.Entities.Auth;
using core.Entities.Setting;
using core.Models.Setting;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Setting;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;
using services.Configurations;
using Services.Email;
using Services.Helper;
using static core.Enum.Enum;

namespace services.Common.Commands.SendPublicOtp;

public sealed class SendPublicOtpHandler(
    IGenericRepository<Otp> otpRepository,
    IMailTemplateRepositiory mailTemplateRepositiory,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    IUserRepository userRepository,
    IMapper mapper,
    IOptions<OTPConfiguration> otpConfigurationOptions,
    ISMSService sMSService
) : IRequestHandler<SendPublicOtpCommand>
{
    public async Task Handle(SendPublicOtpCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var user =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await userRepository.GetByEmailForSendOtpAsync(request.Model.Email, cancellationToken)
                : await userRepository.GetByPhoneForSendOtpAsync(request.Model.Phone, cancellationToken);

        if (user != null && request.Model.OtpType == OTP_TYPE.PHONE)
        {
            user.Profile.IsPhoneVerified = false;
            userRepository.Update(user);
        }

        if (user != null && request.Model.OtpType == OTP_TYPE.EMAIL)
        {
            user.Profile.IsEmailVerified = false;
            userRepository.Update(user);
        }

        var oldOtps =
            request.Model.OtpType == OTP_TYPE.EMAIL
                ? await otpRepository.FindByConditionAsync(x =>
                    x.Email == request.Model.Email && !x.Used && x.OtpType == request.Model.OtpType
                )
                : await otpRepository.FindByConditionAsync(x =>
                    x.Phone == request.Model.Phone && !x.Used && x.OtpType == request.Model.OtpType
                );

        // Issuing a new code retires every outstanding one, so only the latest OTP can verify.
        foreach (var oldOtp in oldOtps)
        {
            oldOtp.Used = true;
            otpRepository.Update(oldOtp);
        }
        var otp = new Otp
        {
            Code = OTP.Generate(),
            OtpType = request.Model.OtpType,
            MessageType = request.Model.MessageType,
            Email = request.Model.Email,
            Phone = request.Model.Phone,
            CreationDate = DateTime.UtcNow,
            ExpirationDate = DateTime.UtcNow.AddSeconds(otpConfigurationOptions.Value.ExpirationInSeconds),
            Used = false,
        };

        await otpRepository.AddAsync(otp, cancellationToken);
        if (request.Model.OtpType == OTP_TYPE.EMAIL)
        {
            var mail = await mailTemplateRepositiory.GetByTypeAsync(
                (int)MESSAGE_TYPE.CHANGE_PASSWORD,
                cancellationToken
            );

            string html =
                @"
<!doctype html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width,initial-scale=1"">
  <title>Verify OTP</title>
</head>
<body style=""margin:0;padding:0;background:#f6f7fb;font-family:Arial,Helvetica,sans-serif;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background:#f6f7fb;padding:24px 12px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""600"" cellspacing=""0"" cellpadding=""0"" style=""width:600px;max-width:600px;background:#ffffff;border-radius:14px;overflow:hidden;border:1px solid #eceef5;"">
          <tr>
            <td style=""padding:22px 24px;background:#111827;color:#ffffff;"">
              <div style=""font-size:18px;font-weight:700;letter-spacing:0.2px;"">{{APP_NAME}}</div>
              <div style=""font-size:13px;opacity:0.85;margin-top:4px;"">Verify your account</div>
            </td>
          </tr>

          <tr>
            <td style=""padding:24px;"">
              <div style=""font-size:16px;color:#111827;font-weight:700;margin-bottom:8px;"">
                Your verification code
              </div>

              <div style=""font-size:14px;line-height:20px;color:#374151;margin-bottom:16px;"">
                Hi {{NAME}},<br>
                Use the one-time password (OTP) below to verify your account. This code expires in <b>{{EXPIRY_MINUTES}} minutes</b>.
              </div>

              <div style=""text-align:center;margin:22px 0;"">
                <div style=""display:inline-block;background:#f3f4f6;border:1px dashed #d1d5db;border-radius:12px;padding:14px 18px;"">
                  <div style=""font-size:30px;letter-spacing:8px;font-weight:800;color:#111827;"">{{OTP}}</div>
                </div>
              </div>

              <div style=""font-size:13px;line-height:18px;color:#6b7280;margin-top:14px;"">
                If you didn’t request this code, you can safely ignore this email.
              </div>

              <hr style=""border:none;border-top:1px solid #eef2f7;margin:22px 0;"">
            </td>
          </tr>

          <tr>
            <td style=""padding:14px 24px;background:#fafafa;color:#9ca3af;font-size:12px;"">
              © {{YEAR}} {{APP_NAME}}. All rights reserved.
            </td>
          </tr>
        </table>

        <div style=""max-width:600px;color:#9ca3af;font-size:11px;line-height:16px;margin-top:12px;text-align:center;"">
          Please don’t forward this email—your OTP is confidential.
        </div>
      </td>
    </tr>
  </table>
</body>
</html>";
            html = html.Replace("{{APP_NAME}}", "E-Service")
                .Replace("{{NAME}}", user?.Profile?.FullNameEn)
                .Replace("{{OTP}}", otp.Code)
                .Replace("{{EXPIRY_MINUTES}}", "5")
                .Replace("{{YEAR}}", DateTime.UtcNow.Year.ToString());
            var mailModel = mapper.Map<MailTemplateModel>(mail);
            mailModel = configMailTemplate(mailModel, user?.Profile, request.Model.Email);

            await emailService.Send(request.Model.Email, "Otp", html);

            //await emailService.Send(
            //    request.Model.Email,
            //    "Otp",
            //    EmailTemplates.BuildDefaultEmailTemplate(mailModel, otp.Code)
            //);
        }
        else if (request.Model.OtpType == OTP_TYPE.PHONE)
        {
            try
            {
                var msg =
                    $@"رمز التحقق الخاص بك هو: {otp.Code}

يرجى عدم مشاركة هذا الرمز مع أي شخص حفاظًا على أمان حسابك.

صلاحية الرمز: 10 دقائق.";

                Console.WriteLine($"Sending SMS To: {request.Model.Phone}");
                Console.WriteLine($"Message: {msg}");

                await sMSService.SendAsync(request.Model.Phone, msg);

                Console.WriteLine("SMS SENT SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private MailTemplateModel configMailTemplate(MailTemplateModel template, UserProfile? profile, string email = null)
    {
        template.Description = template.Description.Replace("@USER_NAME", profile?.FullNameEn ?? email);
        template.DescriptionAr = template.DescriptionAr.Replace("@USER_NAME", profile?.FullNameAr ?? email);
        return template;
    }
}
