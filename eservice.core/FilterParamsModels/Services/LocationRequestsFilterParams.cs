using Core.FilterParamsModels;

namespace core.FilterParamsModels.services;

/// <summary>
/// تصفية البحث في سجل الطلبات الخاص بالمقر
/// </summary>
public sealed class LocationRequestsFilterParams : BaseFilterParams
{
    /// <summary>
    /// رقم الطلب
    /// </summary>
    public string? ApplicationNumber { get; set; }

    /// <summary>
    /// اسم الفعالية - يبحث في الاسم العربي أو الانجليزي
    /// </summary>
    public string? EventName { get; set; }

    /// <summary>
    /// تاريخ الفعالية - من
    /// </summary>
    public DateTime? EventDateFrom { get; set; }

    /// <summary>
    /// تاريخ الفعالية - إلى
    /// </summary>
    public DateTime? EventDateTo { get; set; }

    public override string Schema => "Services";
}
