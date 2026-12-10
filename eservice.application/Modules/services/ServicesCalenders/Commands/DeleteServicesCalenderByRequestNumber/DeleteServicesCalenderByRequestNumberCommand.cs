using MediatR;

namespace services.Modules.services.ServicesCalenders.Commands.DeleteServicesCalenderByRequestNumber;

/// <summary>
/// حذف مستندات روزنامة البوابة الإلكترونية الخاصة برقم الطلب
/// </summary>
public sealed record DeleteServicesCalenderByRequestNumberCommand(string RequestNumber, bool removeFromPortal = false)
    : IRequest<int>;
