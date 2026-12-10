using core.Entities.Services;
using core.Models.Services;
using FluentValidation;
using Infrastructure.Interfaces;
using Services.Error;

namespace services.Modules.services.Validations;

public sealed class ServiceAttachmentValidator : AbstractValidator<ServiceAttachmentModel>
{
    public ServiceAttachmentValidator(IGenericRepository<ServiceAttachment> serviceAttachmentRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleForEach(x => x.Urls)
            .MustAsync(
                async (url, ct) =>
                {
                    return await serviceAttachmentRepository.AnyAsync(x => x.AttachmentUrl == url, ct);
                }
            )
            .WithMessage(ErrorMessages.SERVICE_ATTACHMENT_URL_NOT_EXIST)
            .When(x => x.Urls != null && x.Urls.Any());
    }
}
