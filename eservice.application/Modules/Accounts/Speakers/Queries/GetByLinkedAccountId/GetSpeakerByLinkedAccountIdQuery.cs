using core.Models.Accounts.Speakers.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByLinkedAccountId;

public sealed record GetSpeakerByLinkedAccountIdQuery(int LinkedAccountId) : IRequest<ApiResponse<ReadSpeakerModel>>;
