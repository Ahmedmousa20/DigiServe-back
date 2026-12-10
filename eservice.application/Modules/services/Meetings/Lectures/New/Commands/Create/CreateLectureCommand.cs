using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Create;

public sealed record CreateLectureCommand(CreateLectureModel Model) : IRequest<ApplicationRequestResponseModel>;
