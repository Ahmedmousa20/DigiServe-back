using Core.Models.Auth;
using Core.Models.Auth.Register;
using Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.AspNetCore.Identity;
using services.Modules.Authentication.Commands.Login;

namespace services.Modules.Authentication.Queries.CheckRegisterAvailability;

internal sealed class CheckRegisterAvailabilityHandler(
    UserManager<ApplicationUser> userManager,
    Lazy<ApplicationDBContext> dbContext
) : IRequestHandler<CheckRegisterAvailabilityQuery, RegisterAvailabilityResult>
{
    public async Task<RegisterAvailabilityResult> Handle(
        CheckRegisterAvailabilityQuery request,
        CancellationToken cancellationToken
    )
    {
        var db = dbContext.Value;
        var nationalId = request.Model.NationalId?.Trim();
        var email = request.Model.Email?.Trim();
        var phone = request.Model.PhoneNumber?.Trim();

        return new RegisterAvailabilityResult
        {
            NationalIdExists =
                !string.IsNullOrWhiteSpace(nationalId)
                && await RegistrationConflicts.NationalIdExistsAsync(db, userManager, nationalId, cancellationToken),
            EmailExists =
                !string.IsNullOrWhiteSpace(email)
                && await RegistrationConflicts.EmailExistsAsync(db, email, nationalId, cancellationToken),
            PhoneNumberExists =
                !string.IsNullOrWhiteSpace(phone)
                && await RegistrationConflicts.PhoneNumberExistsAsync(db, phone, nationalId, cancellationToken),
        };
    }
}
