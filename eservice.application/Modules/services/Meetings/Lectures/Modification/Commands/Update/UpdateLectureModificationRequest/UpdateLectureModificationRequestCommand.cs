using MediatR;

public sealed record UpdateLectureModificationRequestCommand(int Id, UpdateLectureModificationRequest request)
    : IRequest<bool>;
