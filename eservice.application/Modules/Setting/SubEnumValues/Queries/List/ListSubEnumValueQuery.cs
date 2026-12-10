using core.Entities.Setting;
using MediatR;

namespace services.Modules.Setting.SubEnumValues.Queries.List;

public sealed record ListSubEnumValueQuery(int? FkEnumValueId) : IRequest<IEnumerable<SubEnumValue>>;
