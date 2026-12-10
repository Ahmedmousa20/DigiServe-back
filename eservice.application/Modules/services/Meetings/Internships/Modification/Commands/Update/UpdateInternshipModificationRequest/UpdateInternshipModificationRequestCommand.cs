using core.Models.Services.Meetings.New.WriteModels.Internal;
using MediatR;

public sealed record UpdateInternshipModificationRequestCommand(UpdateInternalMeetingRequestModel Model)
    : IRequest<bool>;
