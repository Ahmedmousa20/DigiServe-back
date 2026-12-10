using System.ComponentModel.DataAnnotations;
using core.Models.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetInboxValidationValues;

public sealed record GetInboxValidationValuesQuery([FromRoute, Required] string requestNumber, ServiceType serviceId) : IRequest<ApplicationInboxValidationValuesModel>;
