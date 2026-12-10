using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Providers;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.New;

internal sealed class NewInvoiceFeeStrategy(
    IConsumptiveInvoiceDataProvider consumptiveInvoiceDataProvider,
    IReservationPeriodCalculator reservationPeriodCalculator
) : IInvoiceFeeStrategy
{
    public RequestProcessType ProcessType => RequestProcessType.New;

    public async Task<double> CalculateAsync(InvoiceCalculationRequest request, CancellationToken cancellationToken)
    {
        if (request.ServiceType != ServiceType.Consumptive)
            return request.ServicePrice.New;

        // The reservation shape is read from the consumptive itself rather than from the Flowable
        // variable or the inbox columns: the applicant can switch between separate days and a
        // continuous range while editing, and those copies are not guaranteed to follow.
        var snapshot = await consumptiveInvoiceDataProvider.GetNewReservationSnapshotAsync(
            request.RequestNumber,
            cancellationToken
        );

        if (snapshot.IsEventHeldOnSeparateDays)
        {
            if (snapshot.Dates.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Consumptive request '{request.RequestNumber}' has no reservation dates."
                );
            }

            var totalDays = snapshot.Dates.Sum(x => Math.Abs((x.DueDateGregorian - x.IssueDateGregorian).TotalDays));

            var units = reservationPeriodCalculator.CalculateUnits(totalDays + snapshot.Dates.Count);

            if (units <= 0)
            {
                throw new InvalidOperationException(
                    $"Consumptive request '{request.RequestNumber}' has invalid reservation period."
                );
            }

            return units * request.ServicePrice.New;
        }

        var issueDate = snapshot.IssueDateGregorian ?? request.IssueDateGregorian;
        var dueDate = snapshot.DueDateGregorian ?? request.DueDateGregorian;

        if (issueDate is null || dueDate is null)
        {
            throw new InvalidOperationException(
                $"Consumptive request '{request.RequestNumber}' is missing its reservation period."
            );
        }

        var continuousDays = Math.Abs(Math.Ceiling((issueDate.Value - dueDate.Value).TotalDays));
        return reservationPeriodCalculator.CalculateUnits(continuousDays + 1) * request.ServicePrice.New;
    }
}
