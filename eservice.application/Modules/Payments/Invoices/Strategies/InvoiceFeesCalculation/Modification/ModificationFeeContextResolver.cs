using core.Entities.Payments;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Providers;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

internal sealed class ModificationFeeContextResolver(
    IConsumptiveInvoiceDataProvider consumptiveInvoiceDataProvider,
    IReservationPeriodCalculator reservationPeriodCalculator
) : IModificationFeeContextResolver
{
    public async Task<ModificationFeeContext> ResolveAsync(
        InvoiceCalculationRequest request,
        CancellationToken cancellationToken
    )
    {
        return request.ServiceType switch
        {
            ServiceType.Consumptive => await ResolveConsumptiveAsync(
                request.RequestNumber,
                request.ServicePrice,
                cancellationToken
            ),

            _ => ResolveDefault(request.ServicePrice),
        };
    }

    private async Task<ModificationFeeContext> ResolveConsumptiveAsync(
        string requestNumber,
        ServicePrice servicePrice,
        CancellationToken cancellationToken
    )
    {
        var snapshot = await consumptiveInvoiceDataProvider.GetModificationSnapshotAsync(
            requestNumber,
            cancellationToken
        );

        if (snapshot is null)
        {
            throw new InvalidOperationException($"Consumptive modification request '{requestNumber}' was not found.");
        }

        // Each side uses its own flag: the modification may switch between separate days and a
        // continuous period, and the side that is on separate days has no continuous Issue/Due dates.
        var originalDays = CalculatePeriodDays(
            snapshot.OriginalDates,
            snapshot.OriginalIssueDateGregorian,
            snapshot.OriginalDueDateGregorian,
            snapshot.OriginalIsEventHeldOnSeparateDays
        );

        var modifiedDays = CalculatePeriodDays(
            snapshot.ModifiedDates,
            snapshot.ModifiedIssueDateGregorian,
            snapshot.ModifiedDueDateGregorian,
            snapshot.ModifiedIsEventHeldOnSeparateDays
        );

        var originalUnits = reservationPeriodCalculator.CalculateUnits(originalDays);
        var modifiedUnits = reservationPeriodCalculator.CalculateUnits(modifiedDays);

        return new ModificationFeeContext
        {
            OriginalPeriodUnits = originalUnits,
            ModifiedPeriodUnits = modifiedUnits,
            FixedDateModificationFee = snapshot.IsDateChanged ? servicePrice.ModificatonDate : 0,
            FixedPlaceModificationFee = snapshot.IsPlaceChanged ? servicePrice.ModificatonLocation : 0,
        };
    }

    private static double CalculatePeriodDays(
        IReadOnlyList<ConsumptiveReservationDateRange> dates,
        DateTime? issueDateGregorian,
        DateTime? dueDateGregorian,
        bool isEventHeldOnSeparateDays
    )
    {
        if (isEventHeldOnSeparateDays)
        {
            return dates.Sum(x => Math.Abs((x.DueDateGregorian - x.IssueDateGregorian).TotalDays)) + dates.Count;
        }

        if (issueDateGregorian is null || dueDateGregorian is null)
        {
            throw new InvalidOperationException("Consumptive modification is missing its reservation period.");
        }

        var totalDays = Math.Abs(Math.Ceiling((issueDateGregorian.Value - dueDateGregorian.Value).TotalDays));

        return totalDays + 1;
    }

    private static ModificationFeeContext ResolveDefault(ServicePrice servicePrice)
    {
        return new ModificationFeeContext
        {
            OriginalPeriodUnits = 0,
            ModifiedPeriodUnits = 0,
            FixedDateModificationFee = servicePrice.ModificatonDate,
            FixedPlaceModificationFee = servicePrice.ModificatonLocation,
        };
    }
}
