using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.SaveDraft;

public sealed record SaveConsumptiveAsDraftCommand(SaveDraftModel Model) : IRequest;
