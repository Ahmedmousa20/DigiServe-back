using Core.Models.Setting;
using MediatR;

namespace services.Modules.Setting.GetEnumValueByFk;

public record GetEnumValueByFkQuery(int EnumMainFk) : IRequest<IEnumerable<EnumValueModel>>;
