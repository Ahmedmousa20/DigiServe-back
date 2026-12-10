namespace core.Models.Services.Meetings.New.WriteModels.Internal;

public sealed record UpdateInternalWorkshopModel(
    string RequestNumber,
    UpdateWorkshopDateModel? dateModel,
    UpdateWorkshopNameModel? nameModel
);
