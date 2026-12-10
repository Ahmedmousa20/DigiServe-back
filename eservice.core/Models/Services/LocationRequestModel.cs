namespace core.Models.services;

/// <summary>
/// صف من سجل الطلبات الخاص بالمقر
/// </summary>
public sealed class LocationRequestModel
{

    /// <summary>
    /// رقم الطلب
    /// </summary>
    public string ApplicationNumber { get; set; }

    /// <summary>
    /// تاريخ إنشاء الطلب
    /// </summary>
    public DateTime CreationDate { get; set; }

    /// <summary>
    /// اسم الفعالية بالعربية
    /// </summary>
    public string? NameAr { get; set; }

    /// <summary>
    /// اسم الفعالية بالانجليزية
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// تاريخ الفعالية - من
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    /// تاريخ الفعالية - إلى
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }
    public TimeOnly? IssueAppointment { get; set; }
    public TimeOnly? DueAppointment { get; set; }
    /// <summary>
    /// الجهة مقدمة الطلب بالعربية
    /// </summary>
    public string? EntityAr { get; set; }

    /// <summary>
    /// الجهة مقدمة الطلب بالانجليزية
    /// </summary>
    public string? EntityEn { get; set; }

    /// <summary>
    /// نوع الطلب بالعربية
    /// </summary>
    public string? ServiceNameAr { get; set; }

    /// <summary>
    /// نوع الطلب بالانجليزية
    /// </summary>
    public string? ServiceNameEn { get; set; }

    /// <summary>
    /// حالة الطلب بالعربية
    /// </summary>
    public string? StatusNameAr { get; set; }

    /// <summary>
    /// حالة الطلب بالانجليزية
    /// </summary>
    public string? StatusNameEn { get; set; }

    /// <summary>
    /// معرف حالة الطلب
    /// </summary>
    public int FKStatusId { get; set; }
}
