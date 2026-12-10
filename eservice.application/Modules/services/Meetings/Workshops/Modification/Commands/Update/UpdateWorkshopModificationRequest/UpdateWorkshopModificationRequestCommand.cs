using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using MediatR;

public sealed record UpdateWorkshopModificationRequestCommand(int Id, UpdateWorkshopModificationRequest request)
    : IRequest<bool>;
