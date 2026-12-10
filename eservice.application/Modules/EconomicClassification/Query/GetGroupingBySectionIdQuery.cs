using core.Models.EconomicClassification;
using MediatR;

namespace services.Modules.EconomicClassification.Query;

//public record GetCategoryByGroupIdQuery(int SectionId) : IRequest<IEnumerable<ClassificationGroupModel>>;
public record GetGroupBySectionIdQuery(int SectionId) : IRequest<IEnumerable<ClassificationGroupModel>>;
