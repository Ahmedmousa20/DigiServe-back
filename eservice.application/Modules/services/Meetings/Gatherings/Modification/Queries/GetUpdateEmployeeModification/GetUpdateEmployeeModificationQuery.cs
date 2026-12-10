using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetUpdateEmployeeModification;

/// <summary>
/// Request to retrieve detailed gathering venue/modification data
/// for the employee update modification screen.
/// </summary>
/// <param name="Id">The Gathering ID.</param>
public sealed record GetUpdateEmployeeModificationQuery(int Id) : IRequest<UpdateEmployeeModification?>;
