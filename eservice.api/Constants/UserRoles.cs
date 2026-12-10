namespace api.Constants;

/// <summary>
/// Centralized, **string-based** role catalog for authorization attributes
/// (e.g., <c>[Authorize(Roles = WebApi.Roles.UserRoles.Internal.LicensingManager)]</c>).
///
/// <para>Values (the right-hand strings) are the **canonical role names** already used in DB/JWT/claims.
/// Property names are made descriptive, while values remain exactly as before to avoid breaking changes.</para>
///
/// <remarks>
/// <b>Role reference (English / العربية)</b>
/// <list type="table">
///   <item>
///     <term><see cref="Internal.Admin"/></term>
///     <description>Administrator / مدير النظام — Value: <c>"Admin"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.SubAdmin"/></term>
///     <description>Sub-Administrator / مدير نظام فرعي — Value: <c>"SubAdmin"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.EmployeeLicensing"/></term>
///     <description>Employee License / موظف التراخيص — Value: <c>"EmpLic"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.LicensingManager"/></term>
///     <description>Director of Licensing Department / مدير ادارة التراخيص — Value: <c>"ManLic"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.GeneralLicensingDirector"/></term>
///     <description>General Director of Licensing / مدير عام ادارة التراخيص — Value: <c>"GenManLic"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.CustomerServiceEmployee"/></term>
///     <description>Customer Service Employee / موظف خدمة العملاء — Value: <c>"EmpCusServ"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.CustomerServiceManager"/></term>
///     <description>Customer Service Manager / مدير خدمة العملاء — Value: <c>"ManCusServ"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.SupportEmployee"/></term>
///     <description>Support Employee / موظف الدعم الفني — Value: <c>"EmpSupport"</c></description>
///   </item>
///   <item>
///     <term><see cref="Internal.SupportManager"/></term>
///     <description>Support Manager / مدير الدعم الفني — Value: <c>"ManSupport"</c></description>
///   </item>
///   <item>
///     <term><see cref="External.Applicant"/></term>
///     <description>Applicant / مقدم الطلب — Value: <c>"Applicant"</c></description>
///   </item>
/// </list>
/// </remarks>
/// </summary>
public static class UserRoles
{
    #region Internal Roles (Organization) — EN/AR docs

    /// <summary>
    /// Internal (organization) roles.
    /// Use these constants directly in <c>[Authorize(Roles = ...)]</c> — values match DB/JWT claims exactly.
    /// </summary>
    public static class Internal
    {
        /// <summary>Administrator / مدير النظام — Value: <c>"Admin"</c></summary>
        public const string Admin = "ef8801e0-01f7-4359-bf2f-3548ef500298";

        /// <summary>Sub-Administrator / مدير نظام فرعي — Value: <c>"SubAdmin"</c></summary>
        public const string SubAdmin = "6e54d9c2-2703-4802-bca2-280f021c64d2";

        /// <summary>Employee License / موظف التراخيص — Value: <c>"EmpLic"</c></summary>
        public const string EmployeeLicensing = "ab9bf00f-18fa-42a0-ac02-a65a84d4064c";

        /// <summary>Director of Licensing Department / مدير ادارة التراخيص — Value: <c>"ManLic"</c></summary>
        public const string LicensingManager = "6e5841ac-b64d-4811-8337-0994d05665d2";

        /// <summary>General Director of Licensing / مدير عام ادارة التراخيص — Value: <c>"GenManLic"</c></summary>
        public const string GeneralLicensingDirector = "54CC1CB4-DF10-4D5A-B089-15AE0A146765";

        /// <summary>CSV for licensing workflow authorization.</summary>
        public const string LicensingCsv =
            EmployeeLicensing + "," + LicensingManager + "," + GeneralLicensingDirector;

        /// <summary>Customer Service Employee / موظف خدمة العملاء — Value: <c>"EmpCusServ"</c></summary>
        public const string CustomerServiceEmployee = "92B2CFF8-E441-4AC8-819B-AEBA9A8BF891";

        /// <summary>Customer Service Manager / مدير خدمة العملاء — Value: <c>"ManCusServ"</c></summary>
        public const string CustomerServiceManager = "FFBE752B-CEB1-42E8-BAF2-166333203F16";

        /// <summary>Support Employee / موظف الدعم الفني — Value: <c>"EmpSupport"</c></summary>
        public const string SupportEmployee = "BA25AF3B-8CF1-439D-9290-4B6AB1FF22BA";

        /// <summary>Support Manager / مدير الدعم الفني — Value: <c>"ManSupport"</c></summary>
        public const string SupportManager = "65A964F8-F13C-4ECD-853E-B86C1D4D72D4";

        public const string ReadOnlyUser = "9C966AF2-3A5C-409C-A367-8913601A45EC"; // مستخدم قراءه فقط

        /// <summary>Extend Invoices User / مستخدم تمديد الفواتير — only job is extending expired invoices.</summary>
        public const string ExtendInvoicesUser = "0120F170-3019-4298-9A81-8FAA3D57954F";

        /// <summary>Update Accounts Data User / مستخدم تحديث بيانات الحسابات — searches and corrects external users' account data.</summary>
        public const string UpdateAccountsDataUser = "14D44E90-3641-462D-AF1F-45FAF49E8B6C";

        /// <summary>All internal roles as an array (handy for policies).</summary>
        public static readonly string[] All =
        {
            Admin,
            SubAdmin,
            EmployeeLicensing,
            LicensingManager,
            GeneralLicensingDirector,
            CustomerServiceEmployee,
            CustomerServiceManager,
            SupportEmployee,
            SupportManager,
            ReadOnlyUser,
            ExtendInvoicesUser,
            UpdateAccountsDataUser,
        };

        /// <summary>CSV for <c>[Authorize(Roles = UserRoles.Internal.AllCsv)]</c>.</summary>
        public static string AllCsv => string.Join(",", All);

        /// <summary>All internal roles except Admin (SubAdmin and all department roles).</summary>
        public static readonly string[] NonAdmin =
        {
            SubAdmin,
            EmployeeLicensing,
            LicensingManager,
            GeneralLicensingDirector,
            CustomerServiceEmployee,
            CustomerServiceManager,
            SupportEmployee,
            SupportManager,
            ReadOnlyUser,
            ExtendInvoicesUser,
            UpdateAccountsDataUser,
        };

        /// <summary>CSV for non-admin internal roles.</summary>
        public static string NonAdminCsv => string.Join(",", NonAdmin);
    }

    #endregion

    #region External Roles (Customers/Partners) — EN/AR docs

    /// <summary>
    /// External roles (customer/partner portal, etc.).
    /// Values match DB/JWT claims exactly.
    /// </summary>
    public static class External
    {
        /// <summary>Applicant / مقدم الطلب — Value: <c>"Applicant"</c></summary>
        public const string Applicant = "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61";

        /// <summary>All external roles as an array.</summary>
        public static readonly string[] All = { Applicant };

        /// <summary>CSV for all external roles.</summary>
        public static string AllCsv => string.Join(",", All);
    }

    #endregion

    #region Aggregates (All roles / CSV helpers)

    /// <summary>All roles (internal + external) as an array.</summary>
    public static string[] All => Internal.All.Concat(External.All).ToArray();

    /// <summary>CSV of all roles (internal + external).</summary>
    public static string AllCsv => string.Join(",", All);

    /// <summary>
    /// Helper to build a CSV from any subset (prevents manual commas/typos).
    /// </summary>
    public static string Csv(params string[] roles) => string.Join(",", roles);

    #endregion

    #region Display Names (English / العربية)

    /// <summary>
    /// English display names for UI/logging (key = canonical role value).
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> EnglishDisplay = new Dictionary<string, string>
    {
        [Internal.Admin] = "Administrator",
        [Internal.SubAdmin] = "Sub-Administrator",
        [Internal.EmployeeLicensing] = "Employee License",
        [Internal.LicensingManager] = "Director of Licensing Department",
        [Internal.GeneralLicensingDirector] = "General Director of Licensing",
        [Internal.CustomerServiceEmployee] = "Customer Service Employee",
        [Internal.CustomerServiceManager] = "Customer Service Manager",
        [Internal.SupportEmployee] = "Support Employee",
        [Internal.SupportManager] = "Support Manager",
        [Internal.ReadOnlyUser] = "Read Only User",
        [Internal.ExtendInvoicesUser] = "Extend Invoices User",
        [Internal.UpdateAccountsDataUser] = "Update Accounts Data User",
        [External.Applicant] = "Applicant",
    };

    /// <summary>
    /// Arabic display names for UI/logging (key = canonical role value).
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> ArabicDisplay = new Dictionary<string, string>
    {
        [Internal.Admin] = "مدير النظام",
        [Internal.SubAdmin] = "مدير نظام فرعي",
        [Internal.EmployeeLicensing] = "موظف التراخيص",
        [Internal.LicensingManager] = "مدير ادارة التراخيص",
        [Internal.GeneralLicensingDirector] = "مدير عام ادارة التراخيص",
        [Internal.CustomerServiceEmployee] = "موظف خدمة العملاء",
        [Internal.CustomerServiceManager] = "مدير خدمة العملاء",
        [Internal.SupportEmployee] = "موظف الدعم الفني",
        [Internal.SupportManager] = "مدير الدعم الفني",
        [Internal.ReadOnlyUser] = "مستخدم قراءة فقط",
        [Internal.ExtendInvoicesUser] = "مستخدم تمديد الفواتير",
        [Internal.UpdateAccountsDataUser] = "مستخدم تحديث بيانات الحسابات",
        [External.Applicant] = "مقدم الطلب",
    };

    #endregion
}
