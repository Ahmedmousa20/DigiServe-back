using core.Entities.services;
using static core.Enum.Enum;

namespace core.Models.Services;


public class LicenseVerificationModel
{
    public LicenseStatus Status { get; set; }

    public ApplicationInboxRequest? Request { get; set; }
    public decimal? Amount { get; set; }
}
