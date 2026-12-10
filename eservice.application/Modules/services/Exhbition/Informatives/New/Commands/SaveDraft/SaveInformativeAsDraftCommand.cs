using core.Models.services;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.SaveDraft;

public sealed record SaveInformativeAsDraftCommand(SaveDraftModel Model) : IRequest;
