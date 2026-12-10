namespace core.Extensions;

public sealed class InvoiceNumberGenerator
{

    public static string GenerateNextInvoiceNumber(string? lastInvoiceNumber)
    {
        const string prefix = "500";
        const int sequenceLength = 5;

        if (!IsValidInvoiceNumber(lastInvoiceNumber, prefix, sequenceLength))
        {
            return $"{prefix}{1:D5}";
        }

        var sequencePart = lastInvoiceNumber!.Substring(prefix.Length);
        var lastSequence = int.Parse(sequencePart);

        var nextSequence = lastSequence + 1;

        return $"{prefix}{nextSequence:D5}";
    }

    private static bool IsValidInvoiceNumber(string? invoiceNumber, string prefix, int sequenceLength)
    {
        if (!invoiceNumber.HasValue())
            return false;

        if (!invoiceNumber.StartsWith(prefix))
            return false;

        if (invoiceNumber.Length != prefix.Length + sequenceLength)
            return false;

        var sequencePart = invoiceNumber.Substring(prefix.Length);

        return sequencePart.All(char.IsDigit);
    }

}
