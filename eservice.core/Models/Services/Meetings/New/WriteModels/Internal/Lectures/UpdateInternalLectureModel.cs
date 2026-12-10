using core.Models.Services.Meetings.New.WriteModels.Internal;

namespace core.Models.Services.Meetings.Lectures.New.WriteModels.Internal;

public sealed record UpdateInternalLectureModel(
    string RequestNumber,
    UpdateLectureDateModel? dateModel,
    UpdateLectureNameModel? nameModel
);

public sealed record UpdateInternalLectureModificationModel(
    string RequestNumber,
    UpdateLectureDateModel? dateModel,
    UpdateLectureNameModel? nameModel
);
