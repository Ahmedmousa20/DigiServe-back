namespace core.Models.Services.Meetings.Gatherings.New.WriteModels;

public sealed record UpdateGatheringModel(
    string RequestNumber,
    UpdateGatheringDateModel dateModel,
    UpdateGatheringNameModel? nameModel
);
