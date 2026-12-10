namespace api.Controllers.Integration;

[Route("api/saudi-ministry")]
public class SaudiMinistryCommerceController : ControllerBase
{
    [HttpGet("commerce"), AllowAnonymous]
    public async Task<IActionResult> FetchCommerceDataAsync(
        [FromQuery, Required] string unionNumber,
        CancellationToken cancellationToken
    )
    {
        // Mock test numbers:
        //   7038306861 → valid, has activity 823006 (تشغيل مراكز ومرافق المعارض والمؤتمرات)
        //   7038306862 → valid, WITHOUT activity 823006
        //   7038306863 → expired register (crConfirmDate in the past)
        const string exhibitionCentersActivityId = "823006";
        var (withoutExhibitionCentersActivity, isExpired) = unionNumber switch
        {
            "7038306861" => (false, false),
            "7038306862" => (true, false),
            "7038306863" => (false, true),
            _ => (false, false),
        };
        if (unionNumber is not ("7038306861" or "7038306862" or "7038306863"))
            return BadRequest();

        var response = new Dictionary<string, object?>
        {
            ["yefiResponseHeader"] = new Dictionary<string, object?>
            {
                ["YeFI-Source-Id"] = "ecb1",
                ["YeFI-Time-Stamp"] = "2025-12-08T07:43:10.113Z",
                ["YeFI-Message-Id"] = "8f7d9c6e-3b2a-41f5-a8d7-1e5f93b80c24",
            },
            ["crBasicInfo"] = new
            {
                crNationalNumber = unionNumber,
                crNumber = "1010982671",
                versionNo = 3,
                entityFullNameAr = "مؤسسة أحداث الحلم لتنظيم المعارض والمؤتمرات",
                entityFullNameEn = "Ahdath alhulm Organizing exhibitions and conferences Establishment",
                capital = 5000.0,
                isMain = true,
                isLicenseBased = false,
                hasEcommerce = false,
                inLiquidationProcess = false,
                entityNameLang = new
                {
                    entityNameLangID = 1,
                    entityNameLangDescAr = "اللغة العربية",
                    entityNameLangDescEn = "Arabic Language",
                },
                entityType = new
                {
                    entityTypeID = 2,
                    entityTypeDescAr = "مؤسسة",
                    entityTypeDescEn = "Establishment",
                },
                capitalCurrency = new
                {
                    capitalCurrencyID = 1,
                    capitalCurrencyDescAr = "ريال سعودي",
                    capitalCurrencyDescEn = "Saudi Riyal",
                },
                headquarterCity = new
                {
                    headquarterCityID = 47,
                    headquarterCityNameAr = "حفر الباطن",
                    headquarterCityNameEn = "HAFAR AL BATIN",
                },
                partnersNationality = new
                {
                    partnersNationalityID = 1,
                    partnersNationalityDescAr = "سعودية",
                    partnersNationalityDescEn = "Saudi",
                },
                crIssueDate = new { crIssueDateGregorian = "2024-02-12", crIssueDateHijri = "02-08-1445" },
                crConfirmDate = isExpired
                    ? new { crConfirmDateGregorian = "2025-02-12", crConfirmDateHijri = "13-08-1446" }
                    : new { crConfirmDateGregorian = "2027-02-12", crConfirmDateHijri = "24-08-1447" },
                crStatus = new
                {
                    crStatusID = 1,
                    crStatusDescAr = "نشط",
                    crStatusDescEn = "Active",
                },
            },
            ["crActivities"] = new
            {
                activitiesType = new
                {
                    activitiesTypeID = "2",
                    activitiesTypeDescriptionAr = "Isic",
                    activitiesTypeDescriptionEn = "Isic",
                },
                activityList = new[]
                {
                    new
                    {
                        activityID = "960220",
                        activityDescriptionAr = "الصالونات الرجالية",
                        activityDescriptionEn = "Retail sale of stereo equipment",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "474230",
                        activityDescriptionAr = "البيع بالتجزئة لأجهزة التسجيل والعرض للاشرطة الممغنطة CD - DVD",
                        activityDescriptionEn = "Retail sale of CD and DVD players and recorders",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "823002",
                        activityDescriptionAr = "تنظيم وإدارة المعارض والمؤتمرات",
                        activityDescriptionEn = "Organize, manage and advertise trade fairs, meetings and conferences",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "823004",
                        activityDescriptionAr = "تنظيم وإدارة الحشود",
                        activityDescriptionEn = "Organization and management of crowds",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "823006",
                        activityDescriptionAr = "تشغيل مراكز ومرافق المعارض والمؤتمرات",
                        activityDescriptionEn = "Operation of exhibition and conference centres and facilities",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "823007",
                        activityDescriptionAr = "إدارة المسابقات إلكترونياً",
                        activityDescriptionEn = "Managing competitions electronically",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "932918",
                        activityDescriptionAr = "تنظيم الفعاليات الترفيهية",
                        activityDescriptionEn = "Entertainment events organization",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                    new
                    {
                        activityID = "932933",
                        activityDescriptionAr = "تشغيل مرافق الفعاليات الترفيهية",
                        activityDescriptionEn = "Operation of entertainment events facilities",
                        isPreLicenseIssued = false,
                        isPostLicenseIssued = false,
                    },
                }
                    .Where(a => !withoutExhibitionCentersActivity || a.activityID != exhibitionCentersActivityId)
                    .ToArray(),
            },
            ["contactInformation"] = new
            {
                phoneNo = "0100000000",
                mobileNo = "0508860933",
                email = "new.vip5823@gmail.com",
            },
        };

        return Ok(response);
    }
}
