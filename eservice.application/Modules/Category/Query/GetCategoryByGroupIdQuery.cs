using core.Models.EconomicClassification;
using MediatR;

namespace services.Modules.EconomicClassification.Query;

public record GetCategoryByGroupIdQuery(int GroupId) : IRequest<IEnumerable<CategoryModel>>;


