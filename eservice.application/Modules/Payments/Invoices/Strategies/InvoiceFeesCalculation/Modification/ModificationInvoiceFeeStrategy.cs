using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;

internal sealed class ModificationInvoiceFeeStrategy(
    IModificationFeeContextResolver modificationFeeContextResolver,
    IReservationModificationPricingRule reservationModificationPricingRule
) : IInvoiceFeeStrategy
{
    public RequestProcessType ProcessType => RequestProcessType.ModificationRequest;

    public async Task<double> CalculateAsync(InvoiceCalculationRequest request, CancellationToken cancellationToken)
    {
        var context = await modificationFeeContextResolver.ResolveAsync(request, cancellationToken);

        var amount = 0d;

        if (request.IsDateChanged)
        {
            amount += context.FixedDateModificationFee;

            amount += reservationModificationPricingRule.CalculateAdditionalReservationCharge(
                context.OriginalPeriodUnits,
                context.ModifiedPeriodUnits,
                request.ServicePrice.New
            );
        }

        if (request.IsPlaceChanged)
        {
            amount += context.FixedPlaceModificationFee;
        }

        if (amount <= 0)
        {
            throw new InvalidOperationException(
                $"Modification request '{request.RequestNumber}' has no changes affecting price."
            );
        }

        return amount;
    }
}
