using core.Models.Accounts.Speakers.ReadModels;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByLinkedAccount;

public sealed record GetByLinkedAccountQuery() : IRequest<ReadSpeakerModel>;
