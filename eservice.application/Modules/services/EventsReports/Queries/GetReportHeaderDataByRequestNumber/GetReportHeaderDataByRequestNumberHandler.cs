using AutoMapper;
using core.Models.Services.EventsReports.ReadModels;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.EventsReports.Queries.GetReportHeaderDataByRequestNumber;

public sealed class GetReportHeaderDataByRequestNumberHandler(
    IEventReportRepository eventReportRepository,
    IMediator mediator,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserProfileRepository userProfileRepository,
    IServiceRepository serviceRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetReportHeaderDataByRequestNumberQuery, ReportBaseRequestReadModel>
{
    public async Task<ReportBaseRequestReadModel> Handle(
        GetReportHeaderDataByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var model = await eventReportRepository.GetReportHeaderDataByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        if (model is not null)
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

                model.OrganizerNameAr = organizerName.NameAr;
                model.OrganizerNameEn = organizerName.NameEn;
            }
        }

        return model;
    }
}
