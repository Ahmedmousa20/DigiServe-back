using core.Models.Services;
using core.Models.Services.Meetings.Lectures.New.WriteModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Migrate;

public sealed record MigrateLectureCommand(MigrateLectureModel Model) : IRequest<ApplicationRequestResponseModel>;
