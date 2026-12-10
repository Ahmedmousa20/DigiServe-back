using core.Models.Services.Meetings.New.WriteModels.Internal;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.UpdateInternal;

public sealed record UpdateInternshipInternalCommend(UpdateInternalMeetingRequestModel Model) : IRequest;
