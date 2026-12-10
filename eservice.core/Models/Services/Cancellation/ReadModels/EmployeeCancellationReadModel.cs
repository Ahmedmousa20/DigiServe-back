using core.Entities.services;

namespace core.Models.Services.Cancellation.ReadModels;

public sealed record EmployeeCancellationReadModel(
    CancellationReadModel CancellationReadModel,
    ApplicationInboxRequest? ParentInbox,
    ApplicationInboxRequest? Inbox,
    object? BaseRequest
);
