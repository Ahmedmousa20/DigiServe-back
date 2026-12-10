using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetDraft;

public sealed record GetGatheringDraftQuery(string RequestNumber) : IRequest<CreateGatheringModel>;
