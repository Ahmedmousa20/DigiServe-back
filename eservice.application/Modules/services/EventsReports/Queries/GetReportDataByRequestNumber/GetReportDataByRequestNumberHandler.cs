using AutoMapper;
using core.Models.Services.EventsReports.ReadModels;
using core.Models.Services.EventsReports.WriteModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.EventsReports.Queries.GetReportDataByRequestNumber;

internal sealed class GetReportDataByRequestNumberHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IEventReportRepository eventReportRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMapper mapper
) : IRequestHandler<GetReportDataByRequestNumberQuery, EventReportWrapperModel>
{
    public async Task<EventReportWrapperModel> Handle(
        GetReportDataByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var reportBaseRequest = await eventReportRepository.GetReportHeaderDataByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        if (reportBaseRequest is not null)
        {
            var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
                request.RequestNumber,
                cancellationToken
            );

            if (inbox is not null)
            {
                var organizerName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
                    inbox.EntityTypeId,
                    (int)inbox.FkLinkedAccountId,
                    cancellationToken
                );

                reportBaseRequest.OrganizerNameAr = organizerName.NameAr;
                reportBaseRequest.OrganizerNameEn = organizerName.NameEn;
            }
        }

        var eventReport = await eventReportRepository.GetByRequestNumberAsync(request.RequestNumber, cancellationToken);
        var mainEventReport = eventReport is not null ? mapper.Map<MainEventReportModel>(eventReport) : null;
        return new EventReportWrapperModel { ReportBaseRequest = reportBaseRequest, MainEventReport = mainEventReport };
    }
}
