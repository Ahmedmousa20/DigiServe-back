namespace Core.Models.Auth.Nafath;

public class NafathLoginModel
{
    public string QID { get; set; }
}

public class NafthResponseModel
{
    public string userid { get; set; }
    public string idVersionNo { get; set; }
    public string cardIssueDateHijri { get; set; }
    public string cardIssueDateGregorian { get; set; }
    public string idExpiryDateHijri { get; set; }
    public string idExpiryDateGregorian { get; set; }
    public string iqamaExpiryDateHijri { get; set; }
    public string iqamaExpiryDateGregorian { get; set; }
    public string issueLocationAr { get; set; }
    public string issueLocationEn { get; set; }
    public string arabicFirstName { get; set; }
    public string arabicFatherName { get; set; }
    public string arabicGrandFatherName { get; set; }
    public string arabicFamilyName { get; set; }
    public string arabicName { get; set; }
    public string twoNamesAr { get; set; }
    public string englishFirstName { get; set; }
    public string englishFatherName { get; set; }
    public string englishGrandFatherName { get; set; }
    public string englishFamilyName { get; set; }
    public string englishName { get; set; }
    public string twoNamesEn { get; set; }
    public string dobHijri { get; set; }
    public string dob { get; set; }
    public string nationalityCode { get; set; }
    public string arabicNationality { get; set; }
    public string nationality { get; set; }
    public string gender { get; set; }
    public string language { get; set; }
}
