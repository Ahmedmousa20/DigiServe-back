using core.Models.Accounts.Speakers.ReadModels;
using core.Models.Accounts.Speakers.WriteModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Speakers.Commands.Update;

public sealed record UpdateSpeakerCommand(int LinkedAccountId, WriteSpeakerModel Model)
    : IRequest<ApiResponse<ReadSpeakerModel>>;
