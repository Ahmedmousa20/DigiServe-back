using System.Linq.Expressions;
using System.Reflection;
using core.Entities.services;
using Core.Exceptions;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace eservice.tests;

/// <summary>
/// The "Edit request" menu refuses a second modification while one is under study, but the edit
/// page can be opened directly. The create handlers call this guard so the server refuses it too.
/// </summary>
public class ModificationRequestGuardTests
{
    private const string Parent = "CONF-parent";

    [Fact]
    public async Task A_modification_under_study_blocks_another_one()
    {
        var guard = CreateGuard(Modification(ApplicationRequestStatus.UnderProcessing));

        var error = await Assert.ThrowsAsync<BusinessValidationException>(() =>
            guard.EnsureModificationRequestAllowedAsync(Parent)
        );
        Assert.Equal(ErrorMessages.Guarantee_Request_Modification_NotAllowed_InProgressExists, error.Message);
    }

    [Fact]
    public async Task A_pending_cancellation_blocks_a_modification()
    {
        var guard = CreateGuard(
            Row(ApplicationProcessType.Cancellation, ApplicationRequestStatus.UnderProcessing, Parent)
        );

        var error = await Assert.ThrowsAsync<BusinessValidationException>(() =>
            guard.EnsureModificationRequestAllowedAsync(Parent)
        );
        Assert.Equal(ErrorMessages.Guarantee_Request_Cancellation_LimitExceeded, error.Message);
    }

    [Theory]
    [InlineData(ApplicationRequestStatus.LicenseIssued)]
    [InlineData(ApplicationRequestStatus.RequestRejected)]
    public async Task Finished_modifications_do_not_block_a_new_one(ApplicationRequestStatus status)
    {
        var guard = CreateGuard(Modification(status));

        await guard.EnsureModificationRequestAllowedAsync(Parent);
    }

    [Fact]
    public async Task A_modification_of_another_request_does_not_block()
    {
        var guard = CreateGuard(
            Row(ApplicationProcessType.Modification, ApplicationRequestStatus.UnderProcessing, "CONF-other")
        );

        await guard.EnsureModificationRequestAllowedAsync(Parent);
    }

    private static ApplicationInboxRequest Modification(ApplicationRequestStatus status) =>
        Row(ApplicationProcessType.Modification, status, Parent);

    private static ApplicationInboxRequest Row(
        ApplicationProcessType process,
        ApplicationRequestStatus status,
        string parentRequestNumber
    ) =>
        new()
        {
            RequestNumber = Guid.NewGuid().ToString(),
            ParentRequestNumber = parentRequestNumber,
            ProcessId = (int)process,
            FKStatusId = (int)status,
        };

    private static ApplicationInboxRequestCreationPolicyGuard CreateGuard(params ApplicationInboxRequest[] children)
    {
        var rows = children
            .Append(
                new ApplicationInboxRequest
                {
                    RequestNumber = Parent,
                    FKStatusId = (int)ApplicationRequestStatus.LicenseIssued,
                }
            )
            .AsQueryable();

        var repository = DispatchProxy.Create<IApplicationInboxRequestRepository, InMemoryInboxProxy>();
        ((InMemoryInboxProxy)(object)repository).Rows = rows;

        var constructor = typeof(ApplicationInboxRequestCreationPolicyGuard).GetConstructors().Single();
        return (ApplicationInboxRequestCreationPolicyGuard)
            constructor.Invoke(
                constructor
                    .GetParameters()
                    .Select(p => p.ParameterType == typeof(IApplicationInboxRequestRepository) ? repository : null)
                    .ToArray()
            );
    }

    public class InMemoryInboxProxy : DispatchProxy
    {
        public IQueryable<ApplicationInboxRequest> Rows { get; set; } = null!;

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            var filter = (Expression<Func<ApplicationInboxRequest, bool>>)args![0]!;
            return targetMethod!.Name switch
            {
                "AnyAsync" => Task.FromResult(Rows.Any(filter)),
                "CountAsync" => Task.FromResult(Rows.Count(filter)),
                _ => throw new NotSupportedException(targetMethod.Name),
            };
        }
    }
}
