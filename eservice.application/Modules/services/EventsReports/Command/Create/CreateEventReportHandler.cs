using AutoMapper;
using core.Entities.Setting;
using core.Models.Services.EventsReports.WriteModels;
using infra.Repository.Modules.Services.EventReports;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.EventsReports.Command.Create;
internal sealed class CreateEventReportHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IEventReportRepository eventReportRepository,
    IUserContext userContext
) : IRequestHandler<CreateEventReportCommand, MainEventReportModel>
{
    public async Task<MainEventReportModel> Handle(
        CreateEventReportCommand request,
        CancellationToken cancellationToken
    )
    {
        var eventReport = mapper.Map<EventReport>(request.Model);

        await eventReportRepository.AddAsync(eventReport, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return request.Model;
    }
}
