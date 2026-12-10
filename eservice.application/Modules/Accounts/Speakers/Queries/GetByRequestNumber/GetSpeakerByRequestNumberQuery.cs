using core.Models.Accounts.Speakers.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByRequestNumber;

public sealed record GetSpeakerByRequestNumberQuery(string RequestNumber) : IRequest<ApiResponse<ReadSpeakerModel>>;
