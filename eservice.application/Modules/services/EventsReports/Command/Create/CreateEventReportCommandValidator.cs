using FluentValidation;
using infra.Repository.Modules.Services.EventReports;

namespace services.Modules.services.EventsReports.Command.Create;
public class CreateEventReportCommandValidator
    : AbstractValidator<CreateEventReportCommand>
{
    public CreateEventReportCommandValidator(
        IEventReportRepository eventReportRepository)
    {
        RuleFor(x => x.Model.RequestNumber)
            .NotEmpty()
            .WithMessage("Request number is required.")
            .MustAsync(async (requestNumber, cancellationToken) =>
            {
                return !await eventReportRepository
                    .ExistsForUserAndRequestNumberAsync(
                        requestNumber!,
                        cancellationToken);
            })
            .WithMessage("A report for this request number already exists for the current user.");
    }
}
