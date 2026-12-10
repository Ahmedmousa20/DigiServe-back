using core.Models.Services;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.TakeDecision;

public sealed record TakeDecisionCommand(TakeDecisionModel Model) : IRequest;
