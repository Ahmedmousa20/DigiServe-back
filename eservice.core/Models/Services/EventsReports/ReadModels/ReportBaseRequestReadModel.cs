namespace core.Models.Services.EventsReports.ReadModels;

public class ReportBaseRequestReadModel
{
    public string? ApplicationNumber { get; set; } // رقم الطلب
    public string? RequestNumber { get; set; } // رقم الطلب

    public string? NameAr { get; set; } // الاسم باللغة العربية
    public string? NameEn { get; set; } // الاسم باللغة الإنجليزية

    public string? OrganizerNameAr { get; set; } // اسم الجهة المنظمة
    public string? OrganizerNameEn { get; set; } // اسم الجهة المنظمة
    public string? ManagerNameAr { get; set; } // اسم المدير
    public string? ManagerNameEn { get; set; } // اسم المدير
    public string? MobileNumber { get; set; } // رقم الجوال

    public string? CityAr { get; set; } // المدينة باللغة العربية
    public string? CityEn { get; set; } // المدينة باللغة الإنجليزية

    public string? RegionAr { get; set; } // المنطقة باللغة العربية
    public string? RegionEn { get; set; } // المنطقة باللغة الإنجليزية

    public string? EventTypeNameAr { get; set; } // نوع الفعالية باللغة العربية
    public string? EventTypeNameEn { get; set; } // نوع الفعالية باللغة الإنجليزية

    public string? SectionAr { get; set; } // القسم
    public string? SectionEn { get; set; } // القسم
    public string? GroupAr { get; set; } // المجموعة
    public string? GroupEn { get; set; } // المجموعة
    public string? CategoryAr { get; set; } // الفئة
    public string? CategoryEn { get; set; } // الفئة

    public DateTime? IssueDateGregorian { get; set; } // تاريخ البداية

    public DateTime? DueDateGregorian { get; set; } // تاريخ النهاية

    public string? EventLocationAr { get; set; } // موقع الفعالية
    public string? EventLocationEn { get; set; } // موقع الفعالية

    public double? EventLocationAreaInSquareMeters { get; set; } // مساحة موقع الفعالية بالمتر المربع
    public decimal? RentedAreaInSquareMeters { get; set; } // مقدار المساحة المستأجرة بالمتر المربع
}
