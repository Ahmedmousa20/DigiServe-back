using static core.Enum.Enum;

namespace core.Models.Payments;
public class CreateInvoiceOnlyRequest
{
    public string? RequestNumber { get; set; }
    public ServiceType ServiceType { get; set; }
    public RequestProcessType ProcessType { get; set; }
    public bool IsEventHeldOnSeparateDays { get; set; }
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
}
