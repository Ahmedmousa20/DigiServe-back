using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;

public sealed class WriteHallDataModel
{
    public List<WriteHallModel> Halls { get; set; } = new();
}
