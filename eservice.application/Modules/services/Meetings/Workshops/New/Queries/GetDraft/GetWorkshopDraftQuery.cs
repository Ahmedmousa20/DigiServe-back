using core.Models.services.Meetings.Workshops.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetDraft;

public sealed record GetWorkshopDraftQuery(string RequestNumber) : IRequest<CreateWorkshopModel>;
