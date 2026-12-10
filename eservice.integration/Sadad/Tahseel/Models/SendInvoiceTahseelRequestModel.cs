namespace eservice.integration.Sadad.Tahseel.Models;

public sealed record SendInvoiceTahseelRequestModel(string NationalId, double Amount, string SadadAccount, string RequestNumber);
