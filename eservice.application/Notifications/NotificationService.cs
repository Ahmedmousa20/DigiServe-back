using api.Constants;
using core.Entities.Accounts;
using Core.Entities.Auth;
using core.Entities.Notification;
using core.Entities.Payments;
using core.Entities.services;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Payments;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Services.Email;
using services.Hubs.Notifications;
using services.Templates;
using static core.Enum.Enum;

namespace services.Notifications;

public class NotificationService(
    IHubContext<NotificationHub, INotificationHub> hub,
    IGenericRepository<NotificationAudit> notificationAuditRepository,
    IGenericRepository<UserProfile> userProfileRepository,
    IGenericRepository<LinkedAccount> linkedAccountRepository,
    IGenericRepository<IdentityUserRole<string>> userRolesRepository,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    IInvoiceRepository invoiceRepository,
    SMSTemplates sMSTemplates,
    ISMSService sMSService
) : INotificationService
{
    #region internal
    public async Task SendToAllInternalUsers(ApplicationInboxRequest request)
    {
        var auditNotificationMessage = new NotificationAudit()
        {
            FKStatusId = request.FKStatusId,
            FKServiceId = request.FKServiceId,
            RequestNumber = request.ApplicationNumber,
            ServiceAr = request.ServiceNameAr,
            ServiceEn = request.ServiceNameEn,
            StatusAr = request.StatusNameAr,
            StatusEn = request.StatusNameEn,
        };
        await hub.Clients.Group("Internal").ReceiveMessage(auditNotificationMessage);
        var notificationAuditList = new List<NotificationAudit>();
        var internalRoleIds = new List<string>()
        {
            UserRoles.Internal.EmployeeLicensing,
            UserRoles.Internal.LicensingManager,
            UserRoles.Internal.GeneralLicensingDirector,
        };
        var userIds = (await userRolesRepository.FindByConditionAsync(x => internalRoleIds.Contains(x.RoleId))).Select(
            l => l.UserId
        );
        var internalProfileIds = (
            await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
        ).Select(p => p.Id);
        foreach (var item in internalProfileIds)
        {
            var auditNotification = new NotificationAudit()
            {
                FKStatusId = request.FKStatusId,
                FKServiceId = request.FKServiceId,
                RequestNumber = request.ApplicationNumber,
                ServiceAr = request.ServiceNameAr,
                ServiceEn = request.ServiceNameEn,
                StatusAr = request.StatusNameAr,
                StatusEn = request.StatusNameEn,
                FKUserProfileId = item,
            };
            notificationAuditList.Add(auditNotification);
        }
        if (notificationAuditList.Count > 0)
        {
            var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);
            await notificationAuditRepository.AddRangeAsync(notificationAuditList);
            await unitOfWork.SaveChangesAsync();
            var isInternalUser =
                userRolesRepository.FindByConditionAsync(x => internalRoleIds.Contains(x.RoleId)).Result.ToList().Count
                > 0;
            var internalProfileEmails = (
                await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
            ).Select(p => p.Email);
            await emailService.Send(
                internalProfileEmails.ToArray(),
                "Service Request",
                EmailTemplates.BuildNotificationEmailTemplateForInternal(
                    request,
                    applicant.FullNameAr,
                    applicant.FullNameEn
                )
            );
        }
    }

    public async Task SendToInternalUser(ApplicationInboxRequest request, int profileId)
    {
        var auditNotificationMessage = new NotificationAudit()
        {
            FKStatusId = request.FKStatusId,
            FKServiceId = request.FKServiceId,
            RequestNumber = request.ApplicationNumber,
            ServiceAr = request.ServiceNameAr,
            ServiceEn = request.ServiceNameEn,
            StatusAr = request.StatusNameAr,
            StatusEn = request.StatusNameEn,
            FKUserProfileId = profileId,
        };
        var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);

        await hub.Clients.Group(profileId.ToString()).ReceiveMessage(auditNotificationMessage);
        await notificationAuditRepository.AddAsync(auditNotificationMessage);
        await unitOfWork.SaveChangesAsync();
        var profile = await userProfileRepository.GetByFilterAsync(p => p.Id == profileId);
        await emailService.Send(
            profile.Email,
            "Service Request",
            EmailTemplates.BuildNotificationEmailTemplateForInternal(
                request,
                applicant.FullNameAr,
                applicant.FullNameEn
            )
        );
        var message = await sMSTemplates.GenerateInternalSMSContentAsync(request);
        if (message != string.Empty && profile.Phone is not null)
            await sMSService.SendAsync(profile.Phone, message);
    }

    public async Task SendToLicenseEmployees(ApplicationInboxRequest request)
    {
        var auditNotificationMessage = new NotificationAudit()
        {
            FKStatusId = request.FKStatusId,
            FKServiceId = request.FKServiceId,
            RequestNumber = request.ApplicationNumber,
            ServiceAr = request.ServiceNameAr,
            ServiceEn = request.ServiceNameEn,
            StatusAr = request.StatusNameAr,
            StatusEn = request.StatusNameEn,
        };
        await hub.Clients.Group("EmpLic").ReceiveMessage(auditNotificationMessage);
        var notificationAuditList = new List<NotificationAudit>();
        var userIds = (
            await userRolesRepository.FindByConditionAsync(x => x.RoleId == UserRoles.Internal.EmployeeLicensing)
        ).Select(l => l.UserId);
        var internalProfileIds = (
            await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
        ).Select(p => p.Id);
        foreach (var item in internalProfileIds)
        {
            var auditNotification = new NotificationAudit()
            {
                FKStatusId = request.FKStatusId,
                FKServiceId = request.FKServiceId,
                RequestNumber = request.ApplicationNumber,
                ServiceAr = request.ServiceNameAr,
                ServiceEn = request.ServiceNameEn,
                StatusAr = request.StatusNameAr,
                StatusEn = request.StatusNameEn,
                FKUserProfileId = item,
            };
            notificationAuditList.Add(auditNotification);
        }
        if (notificationAuditList.Count > 0)
        {
            var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);

            await notificationAuditRepository.AddRangeAsync(notificationAuditList);
            await unitOfWork.SaveChangesAsync();

            var internalProfileEmails = (
                await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
            ).Select(p => p.Email);
            await emailService.Send(
                internalProfileEmails.ToArray(),
                "Service Request",
                EmailTemplates.BuildNotificationEmailTemplateForInternal(
                    request,
                    applicant.FullNameAr,
                    applicant.FullNameEn
                )
            );
        }
    }

    public async Task SendToLicenseManagers(ApplicationInboxRequest request)
    {
        var auditNotificationMessage = new NotificationAudit()
        {
            FKStatusId = request.FKStatusId,
            FKServiceId = request.FKServiceId,
            RequestNumber = request.ApplicationNumber,
            ServiceAr = request.ServiceNameAr,
            ServiceEn = request.ServiceNameEn,
            StatusAr = request.StatusNameAr,
            StatusEn = request.StatusNameEn,
        };
        await hub.Clients.Group("ManLic").ReceiveMessage(auditNotificationMessage);
        var notificationAuditList = new List<NotificationAudit>();
        var userIds = (
            await userRolesRepository.FindByConditionAsync(x => x.RoleId == UserRoles.Internal.LicensingManager)
        ).Select(l => l.UserId);
        var internalProfileIds = (
            await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
        ).Select(p => p.Id);
        foreach (var item in internalProfileIds)
        {
            var auditNotification = new NotificationAudit()
            {
                FKStatusId = request.FKStatusId,
                FKServiceId = request.FKServiceId,
                RequestNumber = request.ApplicationNumber,
                ServiceAr = request.ServiceNameAr,
                ServiceEn = request.ServiceNameEn,
                StatusAr = request.StatusNameAr,
                StatusEn = request.StatusNameEn,
                FKUserProfileId = item,
            };
            notificationAuditList.Add(auditNotification);
        }
        if (notificationAuditList.Count > 0)
        {
            var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);

            await notificationAuditRepository.AddRangeAsync(notificationAuditList);
            await unitOfWork.SaveChangesAsync();

            var internalProfileEmails = (
                await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
            ).Select(p => p.Email);
            await emailService.Send(
                internalProfileEmails.ToArray(),
                "Service Request",
                EmailTemplates.BuildNotificationEmailTemplateForInternal(
                    request,
                    applicant.FullNameAr,
                    applicant.FullNameEn
                )
            );
        }
    }

    public async Task SendToLicenseGeneralManagers(ApplicationInboxRequest request)
    {
        var auditNotificationMessage = new NotificationAudit()
        {
            FKStatusId = request.FKStatusId,
            FKServiceId = request.FKServiceId,
            RequestNumber = request.ApplicationNumber,
            ServiceAr = request.ServiceNameAr,
            ServiceEn = request.ServiceNameEn,
            StatusAr = request.StatusNameAr,
            StatusEn = request.StatusNameEn,
        };
        await hub.Clients.Group("GenManLic").ReceiveMessage(auditNotificationMessage);
        var notificationAuditList = new List<NotificationAudit>();
        var userIds = (
            await userRolesRepository.FindByConditionAsync(x => x.RoleId == UserRoles.Internal.GeneralLicensingDirector)
        ).Select(l => l.UserId);
        var internalProfileIds = (
            await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
        ).Select(p => p.Id);
        foreach (var item in internalProfileIds)
        {
            var auditNotification = new NotificationAudit()
            {
                FKStatusId = request.FKStatusId,
                FKServiceId = request.FKServiceId,
                RequestNumber = request.ApplicationNumber,
                ServiceAr = request.ServiceNameAr,
                ServiceEn = request.ServiceNameEn,
                StatusAr = request.StatusNameAr,
                StatusEn = request.StatusNameEn,
                FKUserProfileId = item,
            };
            notificationAuditList.Add(auditNotification);
        }
        if (notificationAuditList.Count > 0)
        {
            var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);

            await notificationAuditRepository.AddRangeAsync(notificationAuditList);
            await unitOfWork.SaveChangesAsync();

            var internalProfileEmails = (
                await userProfileRepository.FindByConditionAsync(p => userIds.Contains(p.FkUserId))
            ).Select(p => p.Email);
            await emailService.Send(
                internalProfileEmails.ToArray(),
                "Service Request",
                EmailTemplates.BuildNotificationEmailTemplateForInternal(
                    request,
                    applicant.FullNameAr,
                    applicant.FullNameEn
                )
            );
        }
    }

    public async Task<int> GetUnreadCountByProfileIdAsync(int userProfileId)
    {
        return await notificationAuditRepository.CountAsync(n => n.FKUserProfileId == userProfileId && !n.IsRead);
    }

    public async Task MarkAllAsReadForProfileAsync(int userProfileId)
    {
        var unreadNotifications = await notificationAuditRepository.FindByConditionAsync(n =>
            n.FKUserProfileId == userProfileId && !n.IsRead
        );

        foreach (var n in unreadNotifications)
        {
            n.IsRead = true;
        }

        if (unreadNotifications.Any())
        {
            await notificationAuditRepository.UpdateRange(unreadNotifications);
            await unitOfWork.SaveChangesAsync();
        }
    }
    #endregion
    #region external
    public async Task SendToApplicant(
        ApplicationInboxRequest request,
        NotificationTemplateType? templateType = null,
        string? rejectionReasons = null
    )
    {
        var linkedAccount = await linkedAccountRepository.GetByFilterAsync(l =>
            l.UserProfileId == request.CreationUserId && l.EntityTypeId == request.EntityTypeId
        );
        if (linkedAccount is not null)
        {
            var notificationaAudit = new NotificationAudit()
            {
                FKStatusId = request.FKStatusId,
                FKServiceId = request.FKServiceId,
                RequestNumber = request.ApplicationNumber,
                ServiceAr = request.ServiceNameAr,
                ServiceEn = request.ServiceNameEn,
                StatusAr = request.StatusNameAr,
                StatusEn = request.StatusNameEn,
                FKLinkedAccountId = linkedAccount.Id,
            };
            await hub.Clients.Group(linkedAccount.RequestId).ReceiveMessage(notificationaAudit);
            await notificationAuditRepository.AddAsync(notificationaAudit);
            await unitOfWork.SaveChangesAsync();

            if (templateType == null)
            {
                if (request.EntityTypeId == (int)EntityTypesEnum.CapabilitiesHeadquarter)
                {
                    templateType = NotificationTemplateType.CapabilitiesHeadquarterHosting;
                }
                else
                {
                    templateType = request.FKStatusId switch
                    {
                        (int)ApplicationStatusEnum.UnderProcessing =>
                            NotificationTemplateType.RequestCreatedSuccessfully,
                        (int)ApplicationStatusEnum.PendingRequestSelection =>
                            NotificationTemplateType.RequestCreatedSuccessfully,
                        (int)ApplicationStatusEnum.RequestRejected => NotificationTemplateType.RequestRejected,
                        (int)ApplicationStatusEnum.ReturnedForModification =>
                            NotificationTemplateType.ReturnedForModificationDecision,
                        (int)ApplicationStatusEnum.PendingInvoicePayment => NotificationTemplateType.BillGenerated,
                        (int)ApplicationStatusEnum.LicenseIssued => NotificationTemplateType.LicenseGenerated,
                        _ => NotificationTemplateType.RequestCreatedSuccessfully,
                    };
                }
            }

            Invoice? invoice = null;
            if (request.RequestNumber is not null)
            {
                invoice = await invoiceRepository.GetByRequestIdAsync(request.RequestNumber);
            }

            var applicant = await userProfileRepository.GetByIdAsync((int)request.CreationUserId);
            var (subject, emailHtml) = NotificationTemplateData.BuildNotificationEmail(
                request,
                templateType.Value,
                applicant?.FullNameAr,
                applicant?.FullNameEn,
                invoice,
                rejectionReasons
            );

            await emailService.Send(linkedAccount.Email, subject, emailHtml);
            var message = await sMSTemplates.GenerateApplicantSMSContentAsync(request);
            if (message != string.Empty)
                await sMSService.SendAsync(linkedAccount.PhoneNumber, message);
        }
    }

    public async Task<int> GetUnreadCountByLinkedAccountIdAsync(int linkedAccountId)
    {
        return await notificationAuditRepository.CountAsync(n => n.FKLinkedAccountId == linkedAccountId && !n.IsRead);
    }

    public async Task MarkAllAsReadForLinkedAccountAsync(int linkedAccountId)
    {
        var unreadNotifications = await notificationAuditRepository.FindByConditionAsync(n =>
            n.FKLinkedAccountId == linkedAccountId && !n.IsRead
        );

        foreach (var n in unreadNotifications)
        {
            n.IsRead = true;
        }

        if (unreadNotifications.Any())
        {
            await notificationAuditRepository.UpdateRange(unreadNotifications);
            await unitOfWork.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<NotificationAudit>> getLastThreeNotificationsForLinkedAccount(int linkedAccountId)
    {
        var lastNotifications = (
            await notificationAuditRepository.FindByConditionAsync(n => n.FKLinkedAccountId == linkedAccountId)
        )
            .OrderByDescending(n => n.Id)
            .Take(3);
        return lastNotifications;
    }

    public async Task<IEnumerable<NotificationAudit>> getLastThreeNotificationsForProfile(int profileId)
    {
        var lastNotifications = (
            await notificationAuditRepository.FindByConditionAsync(n => n.FKUserProfileId == profileId)
        )
            .OrderByDescending(n => n.Id)
            .Take(3);
        return lastNotifications;
    }
    #endregion
}
