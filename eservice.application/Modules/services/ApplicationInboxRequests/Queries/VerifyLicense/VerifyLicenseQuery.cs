using System.ComponentModel.DataAnnotations;
using core.Models.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace services.Modules.services.ApplicationInboxRequests.Queries.VerifyLicense;

public sealed record VerifyLicenseQuery([FromRoute, Required] string licenseNumber) : IRequest<LicenseVerificationModel>;
