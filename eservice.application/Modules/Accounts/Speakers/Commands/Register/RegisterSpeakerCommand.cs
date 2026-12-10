using core.Models.Accounts.Speakers.ReadModels;
using core.Models.Accounts.Speakers.WriteModels;
using MediatR;

namespace services.Modules.Accounts.Speakers.Commands.Register;

public sealed record RegisterSpeakerCommand(WriteSpeakerModel Model) : IRequest<ReadSpeakerModel>;
