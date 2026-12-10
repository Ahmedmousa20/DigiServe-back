namespace core.Models.SharedModels;

public static class RoleNames
{
    public const string ManSupport = "ManSupport";
    public const string SubAdmin = "SubAdmin";
    public const string EmpCusServ = "EmpCusServ";
    public const string Applicant = "Applicant";
    public const string EmpSupport = "EmpSupport";
    public const string Admin = "Admin";
    public const string ManCusServ = "ManCusServ";

    public const string EmpLicName = "EmpLic"; // مسؤول التراخيص
    public const string ManLicName = "ManLic"; // مدير التراخيص
    public const string GenManLicName = "GenManLic"; // مدير عام،
    public const string ReadOnlyUserName = "READ ONLY USER"; // مدير عام،
    public const string ExtendInvoicesUserName = "EXTEND INVOICES USER"; // مستخدم تمديد الفواتير
    public const string UpdateAccountsDataUserName = "UPDATE ACCOUNTS DATA USER"; // مستخدم تحديث بيانات الحسابات

    public const string GenManLic = "54CC1CB4-DF10-4D5A-B089-15AE0A146765"; // مدير عام،
    public const string ManLic = "6e5841ac-b64d-4811-8337-0994d05665d2"; // مدير التراخيص
    public const string EmpLic = "ab9bf00f-18fa-42a0-ac02-a65a84d4064c"; // مسؤول التراخيص
    public const string ReadOnlyUser = "9C966AF2-3A5C-409C-A367-8913601A45EC"; // مسؤول قراءه فقط
    public const string ExtendInvoicesUser = "0120F170-3019-4298-9A81-8FAA3D57954F"; // مستخدم تمديد الفواتير
    public const string UpdateAccountsDataUser = "14D44E90-3641-462D-AF1F-45FAF49E8B6C"; // مستخدم تحديث بيانات الحسابات

    public static readonly Dictionary<string, int> RoleRank = new()
    {
        { RoleNames.GenManLicName, 3 },
        { RoleNames.ManLicName, 2 },
        { RoleNames.EmpLicName, 1 },
    };

    public static List<string> GetRolNamesByIds(List<string> roleIds)
    {
        List<string> rolNames = new();
        foreach (var rolId in roleIds)
        {
            switch (rolId)
            {
                case EmpLic:
                    rolNames.Add(EmpLicName);
                    continue;
                case GenManLic:
                    rolNames.Add(GenManLicName);
                    continue;
                case ManLic:
                    rolNames.Add(ManLicName);
                    continue;
                case Applicant:
                    rolNames.Add(Applicant);
                    continue;
                case ReadOnlyUser:
                    rolNames.Add(ReadOnlyUserName);
                    continue;
                case ExtendInvoicesUser:
                    rolNames.Add(ExtendInvoicesUserName);
                    continue;
                case UpdateAccountsDataUser:
                    rolNames.Add(UpdateAccountsDataUserName);
                    continue;
            }
        }
        return rolNames;
    }
}
