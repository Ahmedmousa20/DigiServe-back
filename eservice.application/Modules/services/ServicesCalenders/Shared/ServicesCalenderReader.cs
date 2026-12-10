using core.Entities.Services;
using core.Models.Services;
using Infrastructure.Interfaces;

namespace services.Modules.services.ServicesCalenders.Shared;

/// <summary>
/// قراءة مستندات روزنامة البوابة الإلكترونية المرتبطة بطلب معين
/// </summary>
public interface IServicesCalenderReader
{
    /// <summary>
    /// مستندات التقويم المسجلة على رقم الطلب، وقائمة فارغة إن لم يكن للطلب تقويم
    /// </summary>
    Task<List<ServicesCalenderDocModel>> GetDocsAsync(string? requestNumber, CancellationToken cancellationToken);
}

public sealed class ServicesCalenderReader(IGenericRepository<ServicesCalender> servicesCalenderRepository)
    : IServicesCalenderReader
{
    public async Task<List<ServicesCalenderDocModel>> GetDocsAsync(
        string? requestNumber,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return new List<ServicesCalenderDocModel>();

        var servicesCalenders = await servicesCalenderRepository.FindByConditionAsync(x =>
            x.RequestNumber == requestNumber
        );

        return servicesCalenders
            .Select(x => new ServicesCalenderDocModel { DocId = x.DocId, DocType = x.DocType })
            .ToList();
    }
}
