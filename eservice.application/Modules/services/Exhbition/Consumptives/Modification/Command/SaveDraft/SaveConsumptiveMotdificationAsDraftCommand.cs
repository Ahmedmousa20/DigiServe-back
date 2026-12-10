using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.SaveDraft;

public sealed record SaveConsumptiveMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
