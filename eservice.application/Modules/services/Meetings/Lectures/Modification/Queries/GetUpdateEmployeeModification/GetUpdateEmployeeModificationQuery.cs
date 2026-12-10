using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetUpdateEmployeeModification;

/// <summary>
/// Request to retrieve detailed Lecture venue/modification data
/// for the employee update modification screen.
/// </summary>
/// <param name="Id">The Lecture ID.</param>
public sealed record GetUpdateEmployeeModificationQuery(int Id) : IRequest<UpdateEmployeeModification?>;
