using Core.Models.Admin.Lookup;
using MediatR;

namespace services.Modules.Lookup.Status.Queries.GetFirstRecord;

public class GetFirstStatusQuery : IRequest<StatusModel>;
