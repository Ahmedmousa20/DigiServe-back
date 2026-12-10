using core.Models.Setting.SurveyDetails;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetExistingIds;

public sealed record GetExistingIdsQuery(SurveyModel Model) : IRequest;
