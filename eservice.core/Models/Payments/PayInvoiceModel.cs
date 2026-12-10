namespace core.Models.Payments;

public sealed record PayInvoiceModel
{
    public string RequestId { get; set; }
    public string Amount { get; set; }
}


