using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumName;
public class UpdateForumNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
