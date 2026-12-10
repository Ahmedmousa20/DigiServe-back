using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Cancellation.WriteModels;
public record CreateCancellationModel(
    CancellationGeneralDataModel CancellationGeneralDataModel,
    MeetingRequestApprovalModel MeetingRequestApprovalModel
    ) : IModelMarker;
