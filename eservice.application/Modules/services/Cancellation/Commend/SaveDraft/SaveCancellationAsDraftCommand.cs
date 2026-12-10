using core.Models.services;
using MediatR;

namespace services.Modules.services.Cancellation.Commend.SaveDraft;
public sealed record SaveCancellationAsDraftCommand(SaveDraftModel Model) : IRequest;

