using core.Models.Services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Create;

public sealed record CreateLectureModificationCommand(CreateLectureModificationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
