using core.Models.Accounts.Speakers.ReadModels;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetBySSN;

public sealed record GetSpeakerBySSNQuery(string Phone, string SSN) : IRequest<ReadSpeakerModel>;
