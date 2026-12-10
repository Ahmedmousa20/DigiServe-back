using core.Entities.Services.CancellationRequest;
using core.Models.Payments;
using core.Models.Services.Cancellation.ReadModels;
using core.Models.SharedModels;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.Meetings.Cancellation;

public sealed class CancellationRepository : GenericRepository<CancellationRequest>, ICancellationRepository
{
    private readonly ApplicationDBContext context;
    private readonly IUserContext userContext;

    public CancellationRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        this.context = context;
        this.userContext = userContext;
    }

    public async Task<CancellationReadModel?> GetCancellationDetailsAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var roleNames = userContext.RoleIds.Exist ? userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        return await (
            from req in context.Cancellation.AsNoTracking()
            where req.RequestNumber == requestNumber

            join inbox in context.ApplicationInboxRequests.AsNoTracking()
                on req.RequestNumber equals inbox.RequestNumber
                into inboxJoin
            from inbox in inboxJoin.DefaultIfEmpty()

            join inv in context.Invoices.AsNoTracking() on req.RequestNumber equals inv.FKRequestId into invJoin
            from inv in invJoin.OrderByDescending(x => x.CreationDate).Take(1).DefaultIfEmpty()

            select new CancellationReadModel
            {
                // ===== TransactionEntityBase =====
                Id = req.Id,
                CreationDate = req.CreationDate,
                CreationUserId = req.CreationUserId,
                // ===== CancellationRequest =====
                RequestNumber = req.RequestNumber,
                ParentRequestNumber = req.ParentRequestNumber,
                ApplicationNumber = inbox.ApplicationNumber,
                CancellationReason = req.CancellationReason,
                AttachementUrl = req.AttachmentUrl,

                // ===== From Inbox =====
                RequestTypeAr = inbox != null ? inbox.ServiceNameAr : null,
                RequestType = inbox != null ? inbox.ServiceNameEn : null,
                FKServiceId = inbox.FKServiceId,

                FKStatusId =
                    inbox == null
                        ? 0
                        : (
                            isInternalUser
                                ? inbox.FKStatusId
                                : (
                                    (inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingGeneralManagerDecision)
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicensingManagerDecision
                                    )
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                                    )
                                    || (inbox.FKStatusId == (int)ApplicationRequestStatus.PendingRequestSelection)
                                        ? (int)ApplicationRequestStatus.UnderProcessing
                                        : inbox.FKStatusId
                                )
                        ),

                Status =
                    inbox == null
                        ? null
                        : (
                            isInternalUser
                                ? inbox.StatusNameEn
                                : (
                                    (inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingGeneralManagerDecision)
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicensingManagerDecision
                                    )
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                                    )
                                    || (inbox.FKStatusId == (int)ApplicationRequestStatus.PendingRequestSelection)
                                        ? "Under Processing"
                                        : inbox.StatusNameEn
                                )
                        ),

                StatusAr =
                    inbox == null
                        ? null
                        : (
                            isInternalUser
                                ? inbox.StatusNameAr
                                : (
                                    (inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingGeneralManagerDecision)
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicensingManagerDecision
                                    )
                                    || (
                                        inbox.FKStatusId
                                        == (int)ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                                    )
                                    || (inbox.FKStatusId == (int)ApplicationRequestStatus.PendingRequestSelection)
                                        ? "قيد الدراسة"
                                        : inbox.StatusNameAr
                                )
                        ),
                // ================================================================================

                EntityName = inbox != null ? inbox.EntityEn : null,
                EntityNameAr = inbox != null ? inbox.EntityAr : null,
                CityAr = inbox != null ? inbox.CityAr : null,
                City = inbox != null ? inbox.CityEn : null,

                AssigneeName = inbox != null ? inbox.EmployeeNameEn : null,
                AssigneeNameAr = inbox != null ? inbox.EmployeeNameAr : null,

                // ===== Applicant =====
                ApplicantNameAr = req.CreationUser != null ? req.CreationUser.FullNameAr : null,
                ApplicantName = req.CreationUser != null ? req.CreationUser.FullNameEn : null,

                ApplicantNationalId = req.CreationUser != null ? req.CreationUser.NationalId : null,
                ApplicantBirthDate = req.CreationUser != null ? req.CreationUser.BirthDate : (DateTime?)null,

                ApplicantEmail = req.CreationUser != null ? req.CreationUser.Email : null,
                ApplicantPhoneNumber = req.CreationUser != null ? req.CreationUser.PhoneNumber : null,

                ApplicantNationalityAr =
                    req.CreationUser != null && req.CreationUser.Nationality != null
                        ? req.CreationUser.Nationality.LookupAr
                        : null,
                ApplicantNationality =
                    req.CreationUser != null && req.CreationUser.Nationality != null
                        ? req.CreationUser.Nationality.LookupEn
                        : null,

                ApplicantGenderAr =
                    req.CreationUser != null && req.CreationUser.Gender != null
                        ? req.CreationUser.Gender.LookupAr
                        : null,
                ApplicantGender =
                    req.CreationUser != null && req.CreationUser.Gender != null
                        ? req.CreationUser.Gender.LookupEn
                        : null,

                ApplicantRegionAr =
                    req.CreationUser != null && req.CreationUser.Region != null
                        ? req.CreationUser.Region.LookupAr
                        : null,
                ApplicantRegion =
                    req.CreationUser != null && req.CreationUser.Region != null
                        ? req.CreationUser.Region.LookupEn
                        : null,

                ApplicantCityAr =
                    req.CreationUser != null && req.CreationUser.City != null ? req.CreationUser.City.SubLookupAr : null,
                ApplicantCity =
                    req.CreationUser != null && req.CreationUser.City != null ? req.CreationUser.City.SubLookupEn : null,

                ApplicantEducationLevelAr =
                    req.CreationUser != null && req.CreationUser.EducationLevel != null
                        ? req.CreationUser.EducationLevel.LookupAr
                        : null,
                ApplicantEducationLevel =
                    req.CreationUser != null && req.CreationUser.EducationLevel != null
                        ? req.CreationUser.EducationLevel.LookupEn
                        : null,

                Invoice =
                    inv == null
                        ? new List<InvoiceModel>()
                        : new List<InvoiceModel>
                        {
                            new()
                            {
                                Id = inv.Id,
                                FKRequestId = inv.FKRequestId,
                                ServiceType = inv.ServiceType,
                                InvoiceNumber = inv.InvoiceNumber,
                                IsPaid = inv.IsPaid,
                                Amount = inv.Amount,
                                AmountDue = inv.AmountDue ?? 0m,
                                PaymentDate = inv.PaymentDate,
                                DueDate = inv.DueDate ?? DateTime.MinValue,
                                ExpiryDate = inv.ExpiryDate ?? DateTime.MinValue,
                                FkBankId = inv.FkBankId,
                                Note = inv.Note,
                                InvoiceAccount = inv.InvoiceAccount,
                            },
                        },
            }
        ).FirstOrDefaultAsync(cancellationToken);
    }

    //public async Task<CancellationReadModel?> GetCancellationDetailsAsync(
    //    string requestNumber,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    return await (
    //        from req in context.Cancellation.AsNoTracking()
    //        where req.RequestNumber == requestNumber

    //        join inbox in context.ApplicationInboxRequests.AsNoTracking()
    //            on req.ParentRequestNumber equals inbox.RequestNumber
    //            into inboxJoin
    //        from inbox in inboxJoin.DefaultIfEmpty()

    //        join inv in context.Invoices.AsNoTracking() on req.RequestNumber equals inv.FKRequestId into invJoin
    //        from inv in invJoin.OrderByDescending(x => x.CreationDate).Take(1).DefaultIfEmpty()

    //        select new CancellationReadModel
    //        {
    //            // ===== TransactionEntityBase =====
    //            Id = req.Id,
    //            CreationDate = req.CreationDate,
    //            CreationUser = req.CreationUser,
    //            //CreationUserId = req.CreationUserId,
    //            //LastUpdateDate = req.LastUpdateDate,
    //            //LastUpdateUserId = req.LastUpdateUserId,

    //            // ===== CancellationRequest =====
    //            RequestNumber = req.RequestNumber,
    //            ParentRequestNumber = req.ParentRequestNumber,
    //            ApplicationNumber = inbox.ApplicationNumber,
    //            CancellationReason = req.CancellationReason,
    //            AttachementUrl = req.AttachmentUrl,

    //            // ===== From Inbox =====
    //            RequestTypeAr = inbox != null ? inbox.ServiceNameAr : null,
    //            RequestType = inbox != null ? inbox.ServiceNameEn : null,
    //            Status = inbox != null ? inbox.StatusNameEn : null,
    //            StatusAr = inbox != null ? inbox.StatusNameAr : null,
    //            EntityName = inbox != null ? inbox.EntityEn : null,
    //            EntityNameAr = inbox != null ? inbox.EntityAr : null,
    //            CityAr = inbox != null ? inbox.CityAr : null,
    //            City = inbox != null ? inbox.CityEn : null,

    //            AssigneeName = inbox != null ? inbox.EmployeeNameEn : null,
    //            AssigneeNameAr = inbox != null ? inbox.EmployeeNameAr : null,

    //            FKStatusId = inbox.FKStatusId,

    //            // ===== Applicant =====

    //            ApplicantNameAr = req.CreationUser != null ? req.CreationUser.FullNameAr : null,
    //            ApplicantName = req.CreationUser != null ? req.CreationUser.FullNameEn : null,

    //            ApplicantNationalId = req.CreationUser != null ? req.CreationUser.NationalId : null,
    //            ApplicantBirthDate = req.CreationUser != null ? req.CreationUser.BirthDate : (DateTime?)null,

    //            ApplicantEmail = req.CreationUser != null ? req.CreationUser.Email : null,
    //            ApplicantPhoneNumber = req.CreationUser != null ? req.CreationUser.PhoneNumber : null,

    //            ApplicantNationalityAr =
    //                req.CreationUser != null && req.CreationUser.Nationality != null
    //                    ? req.CreationUser.Nationality.LookupAr
    //                    : null,
    //            ApplicantNationality =
    //                req.CreationUser != null && req.CreationUser.Nationality != null
    //                    ? req.CreationUser.Nationality.LookupEn
    //                    : null,

    //            ApplicantGenderAr =
    //                req.CreationUser != null && req.CreationUser.Gender != null
    //                    ? req.CreationUser.Gender.LookupAr
    //                    : null,
    //            ApplicantGender =
    //                req.CreationUser != null && req.CreationUser.Gender != null
    //                    ? req.CreationUser.Gender.LookupEn
    //                    : null,

    //            ApplicantRegionAr =
    //                req.CreationUser != null && req.CreationUser.Region != null
    //                    ? req.CreationUser.Region.LookupAr
    //                    : null,
    //            ApplicantRegion =
    //                req.CreationUser != null && req.CreationUser.Region != null
    //                    ? req.CreationUser.Region.LookupEn
    //                    : null,

    //            ApplicantCityAr =
    //                req.CreationUser != null && req.CreationUser.City != null ? req.CreationUser.City.LookupAr : null,
    //            ApplicantCity =
    //                req.CreationUser != null && req.CreationUser.City != null ? req.CreationUser.City.LookupEn : null,

    //            ApplicantEducationLevelAr =
    //                req.CreationUser != null && req.CreationUser.EducationLevel != null
    //                    ? req.CreationUser.EducationLevel.LookupAr
    //                    : null,
    //            ApplicantEducationLevel =
    //                req.CreationUser != null && req.CreationUser.EducationLevel != null
    //                    ? req.CreationUser.EducationLevel.LookupEn
    //                    : null,

    //            Invoice =
    //                inv == null
    //                    ? new List<InvoiceModel>()
    //                    : new List<InvoiceModel>
    //                    {
    //                        new()
    //                        {
    //                            Id = inv.Id,
    //                            FKRequestId = inv.FKRequestId,
    //                            ServiceType = inv.ServiceType,
    //                            InvoiceNumber = inv.InvoiceNumber,
    //                            IsPaid = inv.IsPaid,
    //                            Amount = inv.Amount,
    //                            AmountDue = inv.AmountDue ?? 0m,
    //                            PaymentDate = inv.PaymentDate,
    //                            DueDate = inv.DueDate ?? DateTime.MinValue,
    //                            ExpiryDate = inv.ExpiryDate ?? DateTime.MinValue,
    //                            FkBankId = inv.FkBankId,
    //                            Note = inv.Note,
    //                            InvoiceAccount = inv.InvoiceAccount,
    //                        },
    //                    },
    //        }
    //    ).FirstOrDefaultAsync(cancellationToken);
    //}
}
