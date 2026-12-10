namespace eservice.integration.SaudiMinistryCommerce.Models;

public class CrBasicInfoSaudiMinistryCommerceModel
{
    public string crNationalNumber { get; set; }
    public string crNumber { get; set; }
    public int versionNo { get; set; }
    public string entityFullNameAr { get; set; }
    public string entityFullNameEn { get; set; }
    public double capital { get; set; }
    public bool isMain { get; set; }
    public bool isLicenseBased { get; set; }
    public bool hasEcommerce { get; set; }
    public bool inLiquidationProcess { get; set; }
    public EntityNameLangSaudiMinistryCommerceModel entityNameLang { get; set; }
    public EntityTypeSaudiMinistryCommerceModel entityType { get; set; }
    public CapitalCurrencySaudiMinistryCommerceModel capitalCurrency { get; set; }
    public HeadquarterCitySaudiMinistryCommerceModel headquarterCity { get; set; }
    public PartnersNationalitySaudiMinistryCommerceModel partnersNationality { get; set; }
    public CrIssueDateSaudiMinistryCommerceModel crIssueDate { get; set; }
    public CrConfirmDateSaudiMinistryCommerceModel crConfirmDate { get; set; }
    public CrStatusSaudiMinistryCommerceModel crStatus { get; set; }
}
