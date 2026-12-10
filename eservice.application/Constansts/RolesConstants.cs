using core.Models.SharedModels;

namespace Services.Constants;

public static class RoleConstants
{
    public static readonly Dictionary<string, string> RoleNameToId = new Dictionary<string, string>
    {
        [RoleNames.Admin] = "ef8801e0-01f7-4359-bf2f-3548ef500298",
    };
    public static readonly IReadOnlyDictionary<string, string> RoleIdToName = RoleNameToId.ToDictionary(
        kvp => kvp.Value,
        kvp => kvp.Key
    );
}
