using services.Extensions.GetPaged.Policy;

namespace core.Models.SharedModels.Requests.GetPagedRequest.Policy;
public class DefaultPolicy : IGetPagedFieldPolicy
{
    public List<string>? AllowedFilterFields => null;
    public List<string>? AllowedSortFields => null;
    public List<string>? AllowedIncludeColumns => null;
    public List<string>? AllowedRootColumns => null;
    public List<string>? AllowedSelectFields => null;
    public List<string>? AllowedIncludeFields => null;
}
