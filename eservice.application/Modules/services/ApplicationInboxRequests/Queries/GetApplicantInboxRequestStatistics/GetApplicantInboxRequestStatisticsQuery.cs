using core.Models.services;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetApplicantInboxRequest;

public record GetApplicantInboxRequestStatisticsQuery(List<int> StatusIds, int? LinkedStatusId)
    : IRequest<ApplicantInboxRequestStatisticsModel> { }
