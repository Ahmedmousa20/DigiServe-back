using System.Linq.Expressions;
using core.Entities.services;
using core.Entities.Services.Exhibition.Commercials.Modification;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Entities.Services.Exhibition.Informatives.Modification;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Entities.Services.Summit.Conferences.Modification;
using core.Entities.Services.Summit.Conferences.New;
using core.Entities.Services.Summit.Forums.Modification;
using core.Entities.Services.Summit.Forums.New;
using core.Entities.Services.Summit.Seminars.Modification;
using core.Entities.Services.Summit.Seminars.New;
using core.Extensions;
using Core.FilterParamsModels;
using core.FilterParamsModels.EventReport;
using core.FilterParamsModels.services;
using core.Models.services;
using core.Models.Services;
using core.Models.SharedModels;
using Core.SharedModels.Response;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.ApplicationRequests;

public sealed class ApplicationInboxRequestRepository
    : GenericRepository<ApplicationInboxRequest>,
        IApplicationInboxRequestRepository
{
    IUserContext _userContext;
    private const string RequestNumberColumn = nameof(ApplicationInboxRequest.RequestNumber);

    /// <summary>
    /// صف من سجل الطلبات مع البيانات اللازمة لتحديد جدول الخدمة الذي تقرأ منه التواريخ والمواعيد
    /// </summary>
    private sealed record LocationRequestRow(
        string RequestNumber,
        int ServiceId,
        int ProcessId,
        string? ParentRequestNumber,
        LocationRequestModel Model
    );

    /// <summary>
    /// تواريخ ومواعيد الفعالية كما هي مسجلة في جدول الخدمة
    /// </summary>
    private sealed record ServiceEventSchedule(
        string RequestNumber,
        DateTime? IssueDateGregorian,
        DateTime? DueDateGregorian,
        TimeOnly? IssueAppointment,
        TimeOnly? DueAppointment
    );

    public ApplicationInboxRequestRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        _userContext = userContext;
    }

    /// <summary>
    /// Internal roles that can open the licensing-requests and all-requests lists. They see requests
    /// returned for Civil Defense files correction (status 28) regardless of who is currently assigned.
    /// </summary>
    private static bool IsInternalInboxUser(HashSet<string> roleNames) =>
        roleNames.Contains(RoleNames.EmpLicName)
        || roleNames.Contains(RoleNames.ManLicName)
        || roleNames.Contains(RoleNames.GenManLicName)
        || roleNames.Contains(RoleNames.ReadOnlyUserName)
        || roleNames.Contains(RoleNames.Admin);

    /// <summary>
    /// Get all ApplicationInboxRequest records where FKStatusId is in the given list.
    /// </summary>
    public async Task<(
        int DecisionLogCount,
        int MyTasksCount,
        int finalRequestsCount
    )> GetByStatisticsIdsAsync(
        IEnumerable<int> myTasksStatusIds,
        IEnumerable<int> decisionLogStatusIds,
        IEnumerable<int> finalRequestsStatusIds,
        CancellationToken cancellationToken = default
    )
    {
        var inboxQuery = context.ApplicationInboxRequests.AsNoTracking();
        var isInternalUser = IsInternalInboxUser(_userContext.RoleNames.Value?.ToHashSet() ?? []);

        // Mirrors GetApplicantInboxWithStatusAsync for the internal inbox payload:
        // ApplicantUnderProcessingStatusIds = myTasksStatusIds, Visible = true.
        var applicantInboxCount = await inboxQuery.CountAsync(
            x =>
                myTasksStatusIds.Contains(x.FKStatusId)
                && x.Visible
                && x.ProcessId != (int)RequestProcessType.VisaAttestationRequest
                && !(
                    (
                        x.ProcessId == (int)ApplicationProcessType.Cancellation
                        || x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                    && (
                        x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
                        || x.FKStatusId == (int)ApplicationStatusEnum.RequestRejected
                        || x.FKStatusId == (int)ApplicationStatusEnum.CanceledRequest
                    )
                )
                && (
                    x.CreationUserId == _userContext.ProfileId.Value
                    || (
                        x.FKStatusId
                            != (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense
                        || x.FkCurrentAssigneeUserId == _userContext.UserId.Value
                        || isInternalUser
                    )
                ),
            cancellationToken
        );

        // Mirrors GetVisaAttestationWithPaging for an internal user. The join is
        // important: orphaned visa inbox rows are not returned by that endpoint.
        var visaAttestationCount = await (
            from visa in context.VisaAttestation.AsNoTracking()
            join inbox in inboxQuery on visa.RequestNumber equals inbox.RequestNumber
            where myTasksStatusIds.Contains(inbox.FKStatusId) && inbox.Visible
            select visa
        ).CountAsync(cancellationToken);

        return (
            await context.RequestActionLogs.CountAsync(cancellationToken),
            applicantInboxCount + visaAttestationCount,
            await context
                .Set<ApplicationInboxRequest>()
                .CountAsync(x => finalRequestsStatusIds.Contains(x.FKStatusId), cancellationToken)
        );
    }

    /// <summary>
    /// سجل الطلبات الخاص بالمقر - يجلب الطلبات المرتبطة بالمقر مع التصفية والترتيب والترقيم
    /// </summary>
    public async Task<PaginatedResult<LocationRequestModel>> GetLocationRequestsAsync(
        int locationId,
        LocationRequestsFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    )
    {
        var query = context
            .Set<ApplicationInboxRequest>()
            .AsNoTracking()
            .Where(x => x.FkLocationId == locationId)
            .AsQueryable();

        if (filter is not null)
        {
            // رقم الطلب
            if (filter.ApplicationNumber.HasValue())
                query = query.Where(x => x.ApplicationNumber.Contains(filter.ApplicationNumber));

            // اسم الفعالية - المستخدم قد يبحث بالعربي أو بالانجليزي
            if (filter.EventName.HasValue())
                query = query.Where(x =>
                    (x.NameAr != null && x.NameAr.Contains(filter.EventName))
                    || (x.NameEn != null && x.NameEn.Contains(filter.EventName))
                );

            if (filter.EventDateFrom.HasValue && filter.EventDateTo.HasValue)
            {
                // عند إدخال التاريخين نرجع الطلبات التي تتقاطع فترة فعاليتها مع الفترة المدخلة
                query = query.Where(x =>
                    (x.IssueDateGregorian ?? x.DueDateGregorian).HasValue
                    && (x.DueDateGregorian ?? x.IssueDateGregorian).HasValue
                    && (x.IssueDateGregorian ?? x.DueDateGregorian).Value.Date
                        <= filter.EventDateTo.Value.Date
                    && (x.DueDateGregorian ?? x.IssueDateGregorian).Value.Date
                        >= filter.EventDateFrom.Value.Date
                );
            }
            else if (filter.EventDateFrom.HasValue)
            {
                // تاريخ الفعالية - من
                query = query.Where(x =>
                    x.IssueDateGregorian.HasValue
                    && x.IssueDateGregorian.Value.Date >= filter.EventDateFrom.Value.Date
                );
            }
            else if (filter.EventDateTo.HasValue)
            {
                // تاريخ الفعالية - إلى - الفعالية المقامة في يوم واحد تاريخ نهايتها هو تاريخ بدايتها
                query = query.Where(x =>
                    (x.DueDateGregorian ?? x.IssueDateGregorian).HasValue
                    && (x.DueDateGregorian ?? x.IssueDateGregorian).Value.Date
                        <= filter.EventDateTo.Value.Date
                );
            }
        }

        // الترتيب - تاريخ إنشاء الطلب أو تاريخ الفعالية من / إلى
        bool desc = paging.SortDir?.ToLower() != "asc";

        query = paging.OrderBy switch
        {
            nameof(LocationRequestModel.IssueDateGregorian) => desc
                ? query.OrderByDescending(x => x.IssueDateGregorian)
                : query.OrderBy(x => x.IssueDateGregorian),

            nameof(LocationRequestModel.DueDateGregorian) => desc
                ? query.OrderByDescending(x => x.DueDateGregorian ?? x.IssueDateGregorian)
                : query.OrderBy(x => x.DueDateGregorian ?? x.IssueDateGregorian),

            nameof(LocationRequestModel.CreationDate) => desc
                ? query.OrderByDescending(x => x.CreationDate)
                : query.OrderBy(x => x.CreationDate),

            _ => query.OrderByDescending(x => x.CreationDate),
        };

        // عدد نتائج البحث
        var totalItems = await query.CountAsync(cancellationToken);

        var rows = await query
            .Skip((paging.PageNumber - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(x => new LocationRequestRow(
                x.RequestNumber,
                x.FKServiceId,
                x.ProcessId,
                x.ParentRequestNumber,
                new LocationRequestModel
                {
                    ApplicationNumber = x.ApplicationNumber,
                    CreationDate = x.CreationDate,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    IssueDateGregorian = x.IssueDateGregorian,
                    DueDateGregorian = x.DueDateGregorian,
                    IssueAppointment = x.IssueAppointment,
                    DueAppointment = x.DueAppointment,
                    EntityAr = x.EntityAr,
                    EntityEn = x.EntityEn,
                    ServiceNameAr = x.ServiceNameAr,
                    ServiceNameEn = x.ServiceNameEn,
                    StatusNameAr = x.StatusNameAr,
                    StatusNameEn = x.StatusNameEn,
                    FKStatusId = x.FKStatusId,
                }
            ))
            .ToListAsync(cancellationToken);

        // تواريخ ومواعيد الفعالية تُقرأ من جدول الخدمة أو جدول تعديلها حسب نوع الخدمة ونوع الإجراء
        await ApplyServiceSchedulesAsync(rows, cancellationToken);

        return new PaginatedResult<LocationRequestModel>
        {
            List = rows.Select(x => x.Model).ToList(),
            PaginationInfo = new PagingInfo
            {
                CurrentPage = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    public async Task<PaginatedResult<ApplicantInboxRequestModel>> GetApplicantInboxWithStatusAsync(
        int? profileId,
        ApplicantInboxFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<ApplicationInboxRequest>().AsNoTracking().AsQueryable();
        var roleNames = _userContext.RoleNames.Value?.ToHashSet() ?? [];
        var isInternalUser = IsInternalInboxUser(roleNames);
        if (filter.IsFinalOrders != true)
        {
            query = query.Where(x =>
                // Exclude final cancellation/modification requests
                !(
                    (
                        x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.RequestRejected
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.CanceledRequest
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.RequestRejected
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.CanceledRequest
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                )
                && (
                    // If the current user created the request, bypass the Civil Defense filter
                    x.CreationUserId == _userContext.ProfileId.Value
                    // Internal users can use the all-requests and licensing-requests lists according to their
                    // status filters. Returned Civil Defense corrections must stay visible to the role,
                    // not only to the employee who happened to be assigned at the time of return.
                    || isInternalUser
                    || (
                        x.FKStatusId
                            != (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense
                        || x.FkCurrentAssigneeUserId == _userContext.UserId.Value
                    )
                )
            );
        }
        if (profileId.HasValue)
        {
            query = query.Where(x => x.CreationUserId == profileId.Value);
        }
        else
        {
            // Civil-defense rows are restricted for internal users according to
            // their licensing role and the assignment columns on the request.
            // Keep this filter server-side so clients cannot expose rows by
            // merely changing their local visibility logic.

            var isDirector =
                roleNames.Contains(RoleNames.GenManLicName)
                || roleNames.Contains(RoleNames.ManLicName);
            var isEmployee = roleNames.Contains(RoleNames.EmpLicName);
            // On the All Requests page directors see every civil-defense row, including requests
            // an employee already handled (e.g. returned to the organizer and then corrected).
            var isDirectorOnAllRequests = isDirector && filter.IsFinalOrders == true;

            query = query.Where(x =>
                roleNames.Contains(RoleNames.ReadOnlyUserName)
                || isDirectorOnAllRequests
                || (
                    x.FKStatusId != (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                        && x.FKStatusId
                            != (int)
                                ApplicationStatusEnum.ReturnedAfterApplicantCorrectTheCivilDefenseRequirements
                    || (isDirector && (x.EmployeeUserId == null))
                    || (
                        isEmployee && x.EmployeeUserId != null && x.EmployeeUserId.Trim().Length > 0
                    )
                )
            );
        }
        // الحالات الجديدة التي تعتبر "قيد الدراسة"
        if (filter?.ApplicantUnderProcessingStatusIds is null)
        {
            filter.ApplicantUnderProcessingStatusIds = new int[]
            {
                (int)ApplicationStatusEnum.PendingRequestSelection, // 9
                (int)ApplicationStatusEnum.AwaitingResponsibleDecision, // 10
                (int)ApplicationStatusEnum.AwaitingManagerDecision, // 11
                (int)ApplicationStatusEnum.AwaitingGeneralManagerDecision, // 12
                (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements, // 13
                (int)ApplicationStatusEnum.AwaitingModification, // 14
                (int)ApplicationStatusEnum.ReturnedAfterModification, // 15
                (int)ApplicationStatusEnum.ReturnedForModification, // 26
                (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense, // 14
                (int)ApplicationRequestStatus.ReturnedForModificationToManager, // 31
                // (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense, // 28
            };
        }
        else
        {
            query = query.Where(x =>
                filter.ApplicantUnderProcessingStatusIds.ToList().Contains(x.FKStatusId)
            );
        }

        // ⭐ فلترة حالة الطلب
        if (filter.FKStatusId.HasValue)
        {
            if (filter.FKStatusId.Value == (int)ApplicationStatusEnum.UnderProcessing)
            {
                // إذا اختار المستخدم "قيد الدراسة"
                query = query.Where(x =>
                    filter.ApplicantUnderProcessingStatusIds.ToList().Contains(x.FKStatusId)
                );
            }
            else
            {
                // باقي الحالات القديمة (كما هي)
                query = query.Where(x => x.FKStatusId == filter.FKStatusId.Value);
            }
        }

        if (filter.EmployeeUserId is not null)
            query = query.Where(x => x.EmployeeUserId == filter.EmployeeUserId);

        if (filter.ManagerLicenceUserId is not null)
            query = query.Where(x => x.ManagerLicenceUserId == filter.ManagerLicenceUserId);

        if (filter.GeneralManagerUserId is not null)
            query = query.Where(x => x.GeneralManagerUserId == filter.GeneralManagerUserId);

        // باقي الفلاتر
        if (filter.ApplicationNumber.HasValue())
            query = query.Where(x => x.ApplicationNumber.Contains(filter.ApplicationNumber));

        if (filter.FKServiceId.HasValue)
        {
            query =
                filter.FKServiceId == (int)ServiceType.AccompanyingCommercial
                    ? query.Where(x =>
                        x.FKServiceId == (int)ServiceType.AccompanyingCommercial
                        || x.FKServiceId == (int)ServiceType.AccompanyingConsumptive
                    )
                    : query.Where(x => x.FKServiceId == filter.FKServiceId.Value);
        }

        if (filter.ProcessId.HasValue)
            query = query.Where(x => x.ProcessId == filter.ProcessId.Value);

        if (filter.CreationDateFrom.HasValue)
            query = query.Where(x => x.CreationDate.Date >= filter.CreationDateFrom.Value.Date);

        if (filter.CreationDateTo.HasValue)
            query = query.Where(x => x.CreationDate.Date <= filter.CreationDateTo.Value.Date);

        // المعرض الاستهلاكي المقام في أيام منفصلة لا يحمل تاريخ بداية/نهاية في صندوق الطلبات،
        // فبدايته أول تاريخ بداية ونهايته آخر تاريخ نهاية في جدول الأيام المنفصلة - نفس منطق ApplySeparateDaysSchedulesAsync
        // طلب التعديل يقرأ من جدول التعديل، وما عداه يقرأ من جدول الطلب الجديد

        // تاريخ الفعالية - من: الفعالية التي تنتهي في التاريخ المدخل أو بعده
        if (filter.EventDateFrom.HasValue)
        {
            var eventDateFrom = filter.EventDateFrom.Value.Date;

            var separateDaysNew = context
                .Consumptive.Where(c =>
                    c.IsEventHeldOnSeparateDays == true
                    && c.ConsumptiveDates.Any(d => d.DueDateGregorian.Date >= eventDateFrom)
                )
                .Select(c => c.RequestNumber);

            var separateDaysModification = context
                .ConsumptiveModification.Where(c =>
                    c.IsEventHeldOnSeparateDays == true
                    && c.ConsumptiveDates.Any(d => d.DueDateGregorian.Date >= eventDateFrom)
                )
                .Select(c => c.RequestNumber);

            query = query.Where(x =>
                (
                    (x.DueDateGregorian ?? x.IssueDateGregorian).HasValue
                    && (x.DueDateGregorian ?? x.IssueDateGregorian).Value.Date >= eventDateFrom
                )
                || (
                    x.IssueDateGregorian == null
                    && x.DueDateGregorian == null
                    && x.FKServiceId == (int)ServiceType.Consumptive
                    && (
                        (
                            x.ProcessId != (int)ApplicationProcessType.Modification
                            && separateDaysNew.Contains(x.RequestNumber)
                        )
                        || (
                            x.ProcessId == (int)ApplicationProcessType.Modification
                            && separateDaysModification.Contains(x.RequestNumber)
                        )
                    )
                )
            );
        }

        // تاريخ الفعالية - إلى: الفعالية التي تبدأ في التاريخ المدخل أو قبله
        if (filter.EventDateTo.HasValue)
        {
            var eventDateTo = filter.EventDateTo.Value.Date;

            var separateDaysNew = context
                .Consumptive.Where(c =>
                    c.IsEventHeldOnSeparateDays == true
                    && c.ConsumptiveDates.Any(d => d.IssueDateGregorian.Date <= eventDateTo)
                )
                .Select(c => c.RequestNumber);

            var separateDaysModification = context
                .ConsumptiveModification.Where(c =>
                    c.IsEventHeldOnSeparateDays == true
                    && c.ConsumptiveDates.Any(d => d.IssueDateGregorian.Date <= eventDateTo)
                )
                .Select(c => c.RequestNumber);

            query = query.Where(x =>
                (
                    (x.IssueDateGregorian ?? x.DueDateGregorian).HasValue
                    && (x.IssueDateGregorian ?? x.DueDateGregorian).Value.Date <= eventDateTo
                )
                || (
                    x.IssueDateGregorian == null
                    && x.DueDateGregorian == null
                    && x.FKServiceId == (int)ServiceType.Consumptive
                    && (
                        (
                            x.ProcessId != (int)ApplicationProcessType.Modification
                            && separateDaysNew.Contains(x.RequestNumber)
                        )
                        || (
                            x.ProcessId == (int)ApplicationProcessType.Modification
                            && separateDaysModification.Contains(x.RequestNumber)
                        )
                    )
                )
            );
        }

        if (filter.CreationUserId.HasValue)
            query = query.Where(x => x.CreationUserId == filter.CreationUserId);

        if (filter.RequestNumber is not null)
            query = query.Where(x => x.RequestNumber == filter.RequestNumber);

        if (filter.Visible is not null)
            query = query.Where(x => x.Visible);

        if (filter.EntityTypeId is not null)
            query = query.Where(x => x.EntityTypeId == filter.EntityTypeId);

        if (filter.FkCityId.HasValue)
            query = query.Where(x => x.FkCityId == filter.FkCityId.Value);

        if (filter.FkRegionId.HasValue)
            query = query.Where(x => x.FkRegionId == filter.FkRegionId.Value);

        if (filter.FkLocationId.HasValue)
            query = query.Where(x => x.FkLocationId == filter.FkLocationId.Value);

        if (filter.FkLinkedAccountId.HasValue)
            query = query.Where(x => x.FkLinkedAccountId == filter.FkLinkedAccountId.Value);

        if (!string.IsNullOrWhiteSpace(filter.ServiceNameAr))
            query = query.Where(x => x.ServiceNameAr.Contains(filter.ServiceNameAr));

        if (!string.IsNullOrWhiteSpace(filter.ServiceNameEn))
            query = query.Where(x => x.ServiceNameEn.Contains(filter.ServiceNameEn));

        if (!string.IsNullOrWhiteSpace(filter.FkCurrentAssigneeUserId))
            query = query.Where(x => x.FkCurrentAssigneeUserId == filter.FkCurrentAssigneeUserId);
        if (filter.LicenceNumber is not null)
            query = query.Where(x => x.LicenceNumber == filter.LicenceNumber);

        // Sorting
        if (!string.IsNullOrWhiteSpace(paging.OrderBy))
        {
            bool desc = paging.SortDir?.ToLower() == "desc";

            query = paging.OrderBy switch
            {
                nameof(ApplicantInboxRequestModel.ApplicationNumber) => desc
                    ? query.OrderByDescending(x => x.ApplicationNumber)
                    : query.OrderBy(x => x.ApplicationNumber),

                nameof(ApplicantInboxRequestModel.CreationDate) => desc
                    ? query.OrderByDescending(x => x.CreationDate)
                    : query.OrderBy(x => x.CreationDate),

                nameof(ApplicantInboxRequestModel.StatusNameAr) => desc
                    ? query.OrderByDescending(x => x.Status.NameAr)
                    : query.OrderBy(x => x.Status.NameAr),

                _ => query.OrderByDescending(x => x.CreationDate),
            };
        }

        query = query.Where(x =>
            x.ProcessId != (int)RequestProcessType.VisaAttestationRequest
            || filter.IsFinalOrders == true
        );

        var totalItems = await query.CountAsync(cancellationToken);

        var data = await query
            .Skip((paging.PageNumber - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(x => new ApplicantInboxRequestModel
            {
                Id = x.Id,
                ApplicationNumber = x.ApplicationNumber,
                ServiceNameAr = x.Service.NameAr,
                ServiceNameEn = x.Service.Name,
                RequestNumber = x.RequestNumber,

                // ⭐ إرجاع الحالات الجديدة كـ "قيد الدراسة"
                StatusNameAr =
                    filter.ApplicantUnderProcessingStatusIds.Any(a => a == x.FKStatusId)
                    && profileId != null
                        ? "قيد الدراسة"
                        : x.Status.NameAr,

                StatusNameEn =
                    filter.ApplicantUnderProcessingStatusIds.Any(a => a == x.FKStatusId)
                    && profileId != null
                        ? "Under Processing"
                        : x.Status.Name,
                ProcessNameAr = x.Process.NameAr,
                ProcessNameEn = x.Process.Name,

                ProcessId = x.ProcessId,
                FKStatusId = x.FKStatusId,
                FKServiceId = x.FKServiceId,
                ShortName = x.ShortName,
                CreationDate = x.CreationDate,
                EntityAr = x.EntityAr,
                EntityEn = x.EntityEn,
                TimeProcessing = (
                    DateTime.UtcNow.Date - (x.ExternalReturnTimerStartDate ?? x.CreationDate).Date
                ).Days,
                //            TimeProcessing = x.ExternalReturnTimerStartDate.HasValue
                //? (DateTime.UtcNow.Date - x.ExternalReturnTimerStartDate.Value.Date).Days
                //: 0,
                Visible = x.Visible,
                ApplicantNameAr = context
                    .UserProfile.Where(u => u.Id == x.CreationUserId)
                    .Select(u => u.FullNameAr)
                    .FirstOrDefault(),
                ApplicantNameEn = context
                    .UserProfile.Where(u => u.Id == x.CreationUserId)
                    .Select(u => u.FullNameEn)
                    .FirstOrDefault(),
                ApplicantEmail = context
                    .UserProfile.Where(u => u.Id == x.CreationUserId)
                    .Select(u => u.Email)
                    .FirstOrDefault(),
                ApplicantPhone = context
                    .UserProfile.Where(u => u.Id == x.CreationUserId)
                    .Select(u => u.Phone ?? u.PhoneNumber)
                    .FirstOrDefault(),
                EmployeeUserId = x.EmployeeUserId,
                ManagerLicenceUserId = x.ManagerLicenceUserId,
                GeneralManagerUserId = x.GeneralManagerUserId,
                ParentRequestNumber = x.ParentRequestNumber,
                ManagerLicenceNameAr = x.ManagerLicenceNameAr,
                ManagerLicenceNameEn = x.ManagerLicenceNameEn,
                GeneralManagerNameAr = x.GeneralManagerNameAr,
                GeneralManagerNameEn = x.GeneralManagerNameEn,
                EmployeeNameAr = x.EmployeeNameAr,
                EmployeeNameEn = x.EmployeeNameEn,
                FkCurrentAssigneeUserId = x.FkCurrentAssigneeUserId,
                LicenseDocId = x.LicenseDocId,
                LicenseDocIdEn = x.LicenseDocIdEn,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                LastUpdateDate = x.LastUpdateDate,
                FkLinkedAccountId = x.FkLinkedAccountId,
                EntityTypeId = x.EntityTypeId,
                IssueDateGregorian = x.IssueDateGregorian,
                DueDateGregorian = x.DueDateGregorian,
                CityNameAr = x.City != null ? x.City.SubLookupAr : null,
                CityNameEn = x.City != null ? x.City.SubLookupEn : null,
                RegionNameAr = x.Region != null ? x.Region.LookupAr : null,
                RegionNameEn = x.Region != null ? x.Region.LookupEn : null,
                HostPlaceAr = x.HostPlace != null ? x.HostPlace.NameAr : x.HostPlaceAr,
                HostPlaceEn = x.HostPlace != null ? x.HostPlace.NameEn : x.HostPlaceEn,
                LocationNameAr = context
                    .CapabilitiesHeadquarters.Where(u => u.Id == x.FkLocationId)
                    .Select(u => u.NameAr)
                    .FirstOrDefault(),
                LocationNameEn = context
                    .CapabilitiesHeadquarters.Where(u => u.Id == x.FkLocationId)
                    .Select(u => u.NameEn)
                    .FirstOrDefault(),
                LicenseNumber = x.LicenceNumber,
            })
            .ToListAsync(cancellationToken);

        await ApplyInboxSchedulesAsync(data, cancellationToken);
        if (profileId.HasValue)
            await ApplyDraftShortNamesAsync(data, cancellationToken);

        foreach (var item in data)
        {
            item.CivilDefenseDocId = await GetCivilDefenseDocIdAsync(
                item.FKServiceId,
                item.RequestNumber,
                cancellationToken
            );
        }

        return new PaginatedResult<ApplicantInboxRequestModel>
        {
            List = data,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    private async Task ApplyDraftShortNamesAsync(
        IReadOnlyCollection<ApplicantInboxRequestModel> rows,
        CancellationToken cancellationToken
    )
    {
        var draftRows = rows.Where(x => x.FKStatusId == (int)ApplicationRequestStatus.Draft)
            .ToList();
        if (draftRows.Count == 0)
            return;

        var requestNumbers = draftRows.Select(x => x.RequestNumber).ToList();
        var drafts = await context
            .ApplicantDrafts.AsNoTracking()
            .Where(x => requestNumbers.Contains(x.RequestNumber))
            .ToDictionaryAsync(x => x.RequestNumber, x => x.JsonValue, cancellationToken);

        foreach (var row in draftRows)
            row.ShortName = ReadDraftShortName(drafts.GetValueOrDefault(row.RequestNumber));
    }

    private static string? ReadDraftShortName(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            using var reader = new JsonTextReader(new StringReader(json))
            {
                DateParseHandling = DateParseHandling.None,
            };
            var shortName = JObject
                .Load(reader)
                .Descendants()
                .OfType<JProperty>()
                .FirstOrDefault(x =>
                    x.Name.Equals(
                        nameof(ApplicantInboxRequestModel.ShortName),
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                ?.Value;

            return
                shortName is JValue { Type: JTokenType.String, Value: string value }
                && !string.IsNullOrWhiteSpace(value)
                ? value
                : null;
        }
        catch (JsonReaderException)
        {
            return null;
        }
    }

    private async Task<string?> GetCivilDefenseDocIdAsync(
        int fkServiceId,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return fkServiceId switch
        {
            (int)ServiceType.Informative => await context
                .Informative.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.Consumptive => await context
                .Consumptive.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.Commercial => await context
                .Commercial.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.Conference => await context
                .Conference.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.Forum => await context
                .Forum.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.Seminar => await context
                .Seminar.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.AccompanyingCommercial => await context
                .AccompanyingCommercial.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            (int)ServiceType.AccompanyingConsumptive => await context
                .AccompanyingConsumptive.Where(x => x.RequestNumber == requestNumber)
                .Select(x => x.CivilDefenseDocId)
                .FirstOrDefaultAsync(cancellationToken),

            _ => null,
        };
    }

    public Task<string> GetProcessInstanceByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Set<ApplicationInboxRequest>()
            .AsNoTracking()
            .Where(x => x.RequestNumber == requestNumber)
            .Select(x => x.ProcessInstanceId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsRequestHasAssigneeAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .ApplicationInboxRequests.Where(x => x.RequestNumber == requestNumber)
            .AnyAsync(
                x =>
                    x.EmployeeUserId != null
                    || x.ManagerLicenceUserId != null
                    || x.GeneralManagerUserId != null,
                cancellationToken
            );

    #region reports
    private static readonly int[] OptionalReportServiceIds =
    {
        (int)ServiceType.Gathering,
        (int)ServiceType.Workshop,
        (int)ServiceType.Internship,
        (int)ServiceType.Lecture,
        (int)ServiceType.Exhibition,
        (int)ServiceType.VisaAttestationRequest,
    };

    public async Task<PaginatedResult<ApplicationInboxReportModel>> GetApplicationInboxReportsAsync(
        EventReportFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    )
    {
        var today = DateTime.Today;
        var blockingDate = today.AddDays(-14);

        var query = context
            .ApplicationInboxRequests.AsNoTracking()
            .Where(x =>
                x.ProcessId == (int)ApplicationProcessType.New
                && x.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued
                && !context.EventReport.Any(report => report.RequestNumber == x.RequestNumber)
                && x.CreationUserId == _userContext.ProfileId.Value
                && x.DueDateGregorian.HasValue
                && x.DueDateGregorian.Value < today
            )
            .Select(x => new
            {
                x.RequestNumber,
                x.ApplicationNumber,
                x.ShortName,
                x.IssueDateGregorian,
                EventEndDate = x.DueDateGregorian,
                x.ServiceNameEn,
                x.ServiceNameAr,
                x.FKServiceId,
            });

        // Apply filters before CountAsync and pagination

        if (!string.IsNullOrWhiteSpace(filter.ApplicationNumber))
        {
            query = query.Where(x =>
                x.ApplicationNumber != null
                && x.ApplicationNumber.Contains(filter.ApplicationNumber)
            );
        }

        if (filter.DueDateGregorianFrom.HasValue)
        {
            var startDate = filter.DueDateGregorianFrom.Value.Date;

            query = query.Where(x =>
                x.EventEndDate.HasValue && x.EventEndDate.Value.Date >= startDate
            );
        }

        if (filter.DueDateGregorianTo.HasValue)
        {
            var endDate = filter.DueDateGregorianTo.Value.Date;

            query = query.Where(x =>
                x.EventEndDate.HasValue && x.EventEndDate.Value.Date <= endDate
            );
        }

        if (filter.FkServiceId.HasValue)
        {
            query = query.Where(x => x.FKServiceId == filter.FkServiceId.Value);
        }

        if (filter.ReportStatusId.HasValue)
        {
            var reportStatus = (EventReportStatus)filter.ReportStatusId.Value;

            query = reportStatus switch
            {
                EventReportStatus.BlockedForNonCompletion => query.Where(x =>
                    !OptionalReportServiceIds.Contains(x.FKServiceId)
                    && !context.EventReport.Any(report =>
                        report.RequestNumber == x.RequestNumber && report.ServiceId == x.FKServiceId
                    )
                    && x.EventEndDate.HasValue
                    && x.EventEndDate.Value.Date < blockingDate
                ),

                EventReportStatus.WaitingForCompletion => query.Where(x =>
                    !context.EventReport.Any(report =>
                        report.RequestNumber == x.RequestNumber && report.ServiceId == x.FKServiceId
                    ) && (!x.EventEndDate.HasValue || x.EventEndDate.Value.Date >= blockingDate)
                ),

                _ => query,
            };
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var pageData = await query
            .OrderByDescending(x => x.EventEndDate)
            .Skip((paging.PageNumber - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(cancellationToken);

        var data = new List<ApplicationInboxReportModel>(pageData.Count);

        foreach (var item in pageData)
        {
            var daysSinceEventEnd =
                item.EventEndDate.HasValue && item.EventEndDate.Value.Date < today
                    ? (today - item.EventEndDate.Value.Date).Days
                    : 0;

            data.Add(
                new ApplicationInboxReportModel
                {
                    RequestNumber = item.RequestNumber,
                    ApplicationNumber = item.ApplicationNumber,
                    ShortName = item.ShortName,
                    DueDateGregorian = item.EventEndDate,

                    ServiceNameEn = item.ServiceNameEn,
                    ServiceNameAr = item.ServiceNameAr,

                    ReportStatus = await GetEventReportStatusAsync(
                        item.RequestNumber,
                        item.FKServiceId,
                        item.EventEndDate,
                        cancellationToken
                    ),

                    DaysSinceEventEnd = daysSinceEventEnd,
                    FkServiceId = item.FKServiceId,
                }
            );
        }

        return new PaginatedResult<ApplicationInboxReportModel>
        {
            List = data,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    private async Task<EventReportStatus> GetEventReportStatusAsync(
        string requestNumber,
        int serviceId,
        DateTime? dueDateGregorian,
        CancellationToken cancellationToken = default
    )
    {
        if (OptionalReportServiceIds.Contains(serviceId) || !dueDateGregorian.HasValue)
            return EventReportStatus.WaitingForCompletion;

        var reportExists = await context
            .EventReport.AsNoTracking()
            .AnyAsync(
                x => x.RequestNumber == requestNumber && x.ServiceId == serviceId,
                cancellationToken
            );

        var daysSinceEventEnd = (DateTime.Today - dueDateGregorian.Value.Date).Days;
        return daysSinceEventEnd > 14
            ? EventReportStatus.BlockedForNonCompletion
            : EventReportStatus.WaitingForCompletion;
    }

    #endregion

    public async Task<ApplicationInboxRequest> GetServiceIdByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .ApplicationInboxRequests.Where(x => x.RequestNumber == requestNumber)
            .FirstOrDefaultAsync(cancellationToken);

    #region مواعيد وتواريخ الفعالية حسب نوع الخدمة

    /// <summary>
    /// Share schedule resolution between the inbox/account tables and the location history.
    /// </summary>
    private async Task ApplyInboxSchedulesAsync(
        IReadOnlyCollection<ApplicantInboxRequestModel> rows,
        CancellationToken cancellationToken
    )
    {
        var scheduleRows = rows.Where(x =>
                x.ProcessId == (int)ApplicationProcessType.Modification
                || x.ProcessId == (int)ApplicationProcessType.Cancellation
                || x.FKServiceId == (int)ServiceType.Consumptive
            )
            .Select(x => new LocationRequestRow(
                x.RequestNumber,
                x.FKServiceId,
                x.ProcessId,
                x.ParentRequestNumber,
                new LocationRequestModel
                {
                    IssueDateGregorian = x.IssueDateGregorian,
                    DueDateGregorian = x.DueDateGregorian,
                }
            ))
            .ToList();

        await ApplyServiceSchedulesAsync(scheduleRows, cancellationToken);

        var schedules = scheduleRows.ToDictionary(x => x.RequestNumber, x => x.Model);
        foreach (var row in rows)
        {
            if (!schedules.TryGetValue(row.RequestNumber, out var schedule))
                continue;

            row.IssueDateGregorian = schedule.IssueDateGregorian;
            row.DueDateGregorian = schedule.DueDateGregorian;
        }
    }

    /// <summary>
    /// Cancellations use the parent schedule. Modifications choose their own or their
    /// parent's dates using IsDateChanged in the service projection below.
    /// </summary>
    private async Task ApplyServiceSchedulesAsync(
        IReadOnlyCollection<LocationRequestRow> rows,
        CancellationToken cancellationToken
    )
    {
        if (rows.Count == 0)
            return;

        // Batch parent inbox values as a fallback for services without a schedule table.
        var parentRequestNumbers = rows.Where(x =>
                (
                    x.ProcessId == (int)ApplicationProcessType.Cancellation
                    || x.ProcessId == (int)ApplicationProcessType.Modification
                ) && !string.IsNullOrEmpty(x.ParentRequestNumber)
            )
            .Select(x => x.ParentRequestNumber!)
            .Distinct()
            .ToList();

        var parentSchedules =
            parentRequestNumbers.Count == 0
                ? new Dictionary<string, ServiceEventSchedule>()
                : await context
                    .ApplicationInboxRequests.AsNoTracking()
                    .Where(x => parentRequestNumbers.Contains(x.RequestNumber))
                    .Select(x => new ServiceEventSchedule(
                        x.RequestNumber,
                        x.IssueDateGregorian,
                        x.DueDateGregorian,
                        x.IssueAppointment,
                        x.DueAppointment
                    ))
                    .ToDictionaryAsync(x => x.RequestNumber, cancellationToken);

        var groups = rows.GroupBy(x => new { x.ServiceId, x.ProcessId });

        foreach (var group in groups)
        {
            var isCancellation = group.Key.ProcessId == (int)ApplicationProcessType.Cancellation;
            var isModification = group.Key.ProcessId == (int)ApplicationProcessType.Modification;
            var requestNumbers = group
                .Select(x => isCancellation ? x.ParentRequestNumber : x.RequestNumber)
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(x => x!)
                .Distinct()
                .ToList();
            var serviceType = (ServiceType)group.Key.ServiceId;

            var schedulesTask =
                requestNumbers.Count == 0 ? null
                : isModification
                    ? GetModificationSchedulesAsync(serviceType, requestNumbers, cancellationToken)
                : GetNewRequestSchedulesAsync(serviceType, requestNumbers, cancellationToken);

            var schedules = schedulesTask is null
                ? new Dictionary<string, ServiceEventSchedule>()
                : (await schedulesTask).ToDictionary(x => x.RequestNumber);

            foreach (var row in group)
            {
                var scheduleNumber = isCancellation ? row.ParentRequestNumber : row.RequestNumber;
                ServiceEventSchedule? schedule = null;
                if (!string.IsNullOrEmpty(scheduleNumber))
                    schedules.TryGetValue(scheduleNumber, out schedule);

                if (
                    schedule is null
                    && (isCancellation || isModification)
                    && !string.IsNullOrEmpty(row.ParentRequestNumber)
                )
                    parentSchedules.TryGetValue(row.ParentRequestNumber, out schedule);

                if (schedule is null)
                    continue;

                row.Model.IssueDateGregorian =
                    schedule.IssueDateGregorian ?? row.Model.IssueDateGregorian;
                row.Model.DueDateGregorian =
                    schedule.DueDateGregorian ?? row.Model.DueDateGregorian;
                row.Model.IssueAppointment =
                    schedule.IssueAppointment ?? row.Model.IssueAppointment;
                row.Model.DueAppointment = schedule.DueAppointment ?? row.Model.DueAppointment;
            }
        }
    }

    /// <summary>
    /// جداول الطلبات الجديدة - يرجع null إذا لم يكن للنوع جدول
    /// </summary>
    private Task<List<ServiceEventSchedule>>? GetNewRequestSchedulesAsync(
        ServiceType serviceType,
        List<string> requestNumbers,
        CancellationToken cancellationToken
    ) =>
        serviceType switch
        {
            // الاجتماعات - Meetings.*_New
            ServiceType.Gathering => GetSchedulesAsync<Gathering>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Workshop => GetSchedulesAsync<Workshop>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Internship => GetSchedulesAsync<Internship>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            // المحاضرة تقام في يوم واحد فتاريخ النهاية هو نفسه تاريخ البداية
            ServiceType.Lecture => GetSchedulesAsync<Lecture>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.IssueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),

            // المعارض - Exhibition.*
            ServiceType.Commercial => GetSchedulesAsync<Commercial>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Consumptive => GetSchedulesAsync<Consumptive>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsEventHeldOnSeparateDays == true && x.ConsumptiveDates.Any()
                        ? x.ConsumptiveDates.Min(d => (DateTime?)d.IssueDateGregorian)
                        : x.IssueDateGregorian,
                    x.IsEventHeldOnSeparateDays == true && x.ConsumptiveDates.Any()
                        ? x.ConsumptiveDates.Max(d => (DateTime?)d.DueDateGregorian)
                        : x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Informative => GetSchedulesAsync<Informative>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),

            // القمم - Summit.*_New
            ServiceType.Conference => GetSchedulesAsync<Conference>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Forum => GetSchedulesAsync<Forum>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Seminar => GetSchedulesAsync<Seminar>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.AccompanyingCommercial => GetSchedulesAsync<AccompanyingCommercial>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.AccompanyingConsumptive => GetSchedulesAsync<AccompanyingConsumptive>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IssueDateGregorian,
                    x.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),

            _ => null,
        };

    /// <summary>
    /// جداول طلبات التعديل - يرجع null إذا لم يكن للنوع جدول تعديل
    /// </summary>
    private Task<List<ServiceEventSchedule>>? GetModificationSchedulesAsync(
        ServiceType serviceType,
        List<string> requestNumbers,
        CancellationToken cancellationToken
    ) =>
        serviceType switch
        {
            // الاجتماعات - Meetings.*_Modification
            ServiceType.Gathering => GetSchedulesAsync<GatheringModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Gathering.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Gathering.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Workshop => GetSchedulesAsync<WorkshopModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Workshop.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Workshop.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Internship => GetSchedulesAsync<InternshipModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Internship.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Internship.DueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            // المحاضرة تقام في يوم واحد فتاريخ النهاية هو نفسه تاريخ البداية
            ServiceType.Lecture => GetSchedulesAsync<LectureModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Lecture.IssueDateGregorian,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Lecture.IssueDateGregorian,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),

            // المعارض - Exhibition.*Modification
            ServiceType.Commercial => GetSchedulesAsync<CommercialModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Commercial.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Commercial.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Consumptive => GetSchedulesAsync<ConsumptiveModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged
                        ? (
                            x.IsEventHeldOnSeparateDays == true && x.ConsumptiveDates.Any()
                                ? x.ConsumptiveDates.Min(d => (DateTime?)d.IssueDateGregorian)
                                : x.IssueDateGregorian
                        )
                        : (
                            x.Consumptive.IsEventHeldOnSeparateDays == true
                            && x.Consumptive.ConsumptiveDates.Any()
                                ? x.Consumptive.ConsumptiveDates.Min(d =>
                                    (DateTime?)d.IssueDateGregorian
                                )
                                : x.Consumptive.IssueDateGregorian
                        ),
                    x.IsDateChanged
                        ? (
                            x.IsEventHeldOnSeparateDays == true && x.ConsumptiveDates.Any()
                                ? x.ConsumptiveDates.Max(d => (DateTime?)d.DueDateGregorian)
                                : x.DueDateGregorian
                        )
                        : (
                            x.Consumptive.IsEventHeldOnSeparateDays == true
                            && x.Consumptive.ConsumptiveDates.Any()
                                ? x.Consumptive.ConsumptiveDates.Max(d =>
                                    (DateTime?)d.DueDateGregorian
                                )
                                : x.Consumptive.DueDateGregorian
                        ),
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Informative => GetSchedulesAsync<InformativeModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Informative.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Informative.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),

            // القمم - Summit.*Modification
            ServiceType.Conference => GetSchedulesAsync<ConferenceModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Conference.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Conference.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Forum => GetSchedulesAsync<ForumModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Forum.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Forum.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.Seminar => GetSchedulesAsync<SeminarModification>(
                requestNumbers,
                x => new ServiceEventSchedule(
                    x.RequestNumber,
                    x.IsDateChanged ? x.IssueDateGregorian : x.Seminar.IssueDateGregorian,
                    x.IsDateChanged ? x.DueDateGregorian : x.Seminar.DueDateGregorian,
                    x.TimeFrom,
                    x.TimeTo
                ),
                cancellationToken
            ),
            ServiceType.AccompanyingCommercial =>
                GetSchedulesAsync<AccompanyingCommercialModification>(
                    requestNumbers,
                    x => new ServiceEventSchedule(
                        x.RequestNumber,
                        x.IsDateChanged
                            ? x.IssueDateGregorian
                            : x.AccompanyingCommercial.IssueDateGregorian,
                        x.IsDateChanged
                            ? x.DueDateGregorian
                            : x.AccompanyingCommercial.DueDateGregorian,
                        x.TimeFrom,
                        x.TimeTo
                    ),
                    cancellationToken
                ),
            ServiceType.AccompanyingConsumptive =>
                GetSchedulesAsync<AccompanyingConsumptiveModification>(
                    requestNumbers,
                    x => new ServiceEventSchedule(
                        x.RequestNumber,
                        x.IsDateChanged
                            ? x.IssueDateGregorian
                            : x.AccompanyingConsumptive.IssueDateGregorian,
                        x.IsDateChanged
                            ? x.DueDateGregorian
                            : x.AccompanyingConsumptive.DueDateGregorian,
                        x.TimeFrom,
                        x.TimeTo
                    ),
                    cancellationToken
                ),

            _ => null,
        };

    /// <summary>
    /// كل جداول الخدمات تحمل عمود RequestNumber لكنها لا تشترك في أب واحد، لذلك تتم التصفية عليه بالاسم
    /// </summary>
    private Task<List<ServiceEventSchedule>> GetSchedulesAsync<TRequest>(
        List<string> requestNumbers,
        Expression<Func<TRequest, ServiceEventSchedule>> selector,
        CancellationToken cancellationToken
    )
        where TRequest : class =>
        context
            .Set<TRequest>()
            .AsNoTracking()
            .Where(x => requestNumbers.Contains(EF.Property<string>(x, RequestNumberColumn)))
            .Select(selector)
            .ToListAsync(cancellationToken);

    #endregion
}
