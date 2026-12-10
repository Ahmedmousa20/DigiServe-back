using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.InformativeModification.Command.SaveDraft;

public sealed record SaveInformativeMotdificationAsDraftCommand(SaveDraftModel Model) : IRequest;
