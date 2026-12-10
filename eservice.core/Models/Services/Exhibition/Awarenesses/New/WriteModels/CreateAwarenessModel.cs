using Core.Entities;
using core.Models.Services.Exhibition.Awarenesses.New.Steps;

namespace core.Models.Services.Exhibition.Awarenesses;

public class CreateAwarenessModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }

    public int FKServiceId { get; set; }
    public AwarenessMainDataModel? AwarenessMainData { get; set; }
    public AwarenessAttendanceModel? AwarenessAttendance { get; set; }
    public AwarenessDateModel? AwarenessDate { get; set; }
    public AwarenessEventManagerModel? AwarenessEventManager { get; set; }
    public AwarenessPlaceModel? AwarenessPlace { get; set; }
}
