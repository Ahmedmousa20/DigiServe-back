using core.Models.Services;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Update;

public sealed record UpdateLectureCommand(CreateLectureModel Model) : IRequest<ApplicationRequestResponseModel>;
