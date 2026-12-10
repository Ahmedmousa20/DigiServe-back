using core.Models.Services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Commands.Update;

public sealed record UpdateLectureModificationCommand(UpdateLectureModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
