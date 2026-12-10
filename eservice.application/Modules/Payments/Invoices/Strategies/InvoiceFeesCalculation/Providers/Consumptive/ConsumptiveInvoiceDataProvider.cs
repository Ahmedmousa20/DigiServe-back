using infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification.Consumptive;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.New.Consumptive;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Providers;

internal sealed class ConsumptiveInvoiceDataProvider(
    IConsumptiveRepository consumptiveRepository,
    IConsumptiveModificationRepository consumptiveModificationRepository
) : IConsumptiveInvoiceDataProvider
{
    public async Task<ConsumptiveNewReservationSnapshot> GetNewReservationSnapshotAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        var request = await consumptiveRepository.GetByRequestNumberForCalculateInvoiceAmountAsync(
            requestNumber,
            cancellationToken
        );

        return new ConsumptiveNewReservationSnapshot
        {
            IsEventHeldOnSeparateDays = request.IsEventHeldOnSeparateDays == true,
            IssueDateGregorian = request.IssueDateGregorian,
            DueDateGregorian = request.DueDateGregorian,
            Dates = request
                .ConsumptiveDates.Select(x => new ConsumptiveReservationDateRange
                {
                    IssueDateGregorian = x.IssueDateGregorian,
                    DueDateGregorian = x.DueDateGregorian,
                })
                .ToList(),
        };
    }

    public async Task<ConsumptiveModificationSnapshot?> GetModificationSnapshotAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        var modification = await consumptiveModificationRepository.GetByRequestNumberForCalculateInvoiceAmountAsync(
            requestNumber,
            cancellationToken
        );

        if (modification is null)
            return null;

        return new ConsumptiveModificationSnapshot
        {
            IsDateChanged = modification.IsDateChanged,
            IsPlaceChanged = modification.IsPlaceChanged,

            OriginalIsEventHeldOnSeparateDays = modification.Consumptive.IsEventHeldOnSeparateDays == true,
            ModifiedIsEventHeldOnSeparateDays = modification.IsEventHeldOnSeparateDays == true,

            OriginalIssueDateGregorian = modification.Consumptive.IssueDateGregorian,
            OriginalDueDateGregorian = modification.Consumptive.DueDateGregorian,
            ModifiedIssueDateGregorian = modification.IssueDateGregorian,
            ModifiedDueDateGregorian = modification.DueDateGregorian,

            OriginalDates = modification
                .Consumptive.ConsumptiveDates.Select(x => new ConsumptiveReservationDateRange
                {
                    IssueDateGregorian = x.IssueDateGregorian,
                    DueDateGregorian = x.DueDateGregorian,
                })
                .ToList(),

            ModifiedDates = modification
                .ConsumptiveDates.Select(x => new ConsumptiveReservationDateRange
                {
                    IssueDateGregorian = x.IssueDateGregorian,
                    DueDateGregorian = x.DueDateGregorian,
                })
                .ToList(),
        };
    }
}
