using core.Models.Services.Summit.Steps;
using MediatR;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumDate;
public record class UpdateForumDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required SummitDateModel ForumDate { get; set; }
}
