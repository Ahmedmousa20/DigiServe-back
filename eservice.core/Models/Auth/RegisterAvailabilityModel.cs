using System.ComponentModel.DataAnnotations;

namespace Core.Models.Auth.Register;

// Every field is optional: only the ones supplied are checked. The national id also tells
// the email/phone checks which account's own contact info to ignore.
public class RegisterAvailabilityModel
{
    [MaxLength(50)]
    public string? NationalId { get; set; }

    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }
}

public class RegisterAvailabilityResult
{
    public bool NationalIdExists { get; set; }
    public bool EmailExists { get; set; }
    public bool PhoneNumberExists { get; set; }
}
