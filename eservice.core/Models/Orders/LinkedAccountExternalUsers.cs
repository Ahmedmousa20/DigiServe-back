using Core.Entities;

namespace core.Models.Orders;

public class LinkedAccountExternalUsers : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public int? AccountNumber { get; set; }

    public string ManagerPhone { get; set; }
    public string ManagerNameEn { get; set; }
    public string ManagerNameAr { get; set; }
    public string ManagerEmail { get; set; }
    public int ManagerId { get; set; }

    public bool IsPhoneNumberVerified { get; set; }

    public int EntityTypeId { get; set; }
    public string EntityTypeNameEn { get; set; }
    public string EntityTypeNameAr { get; set; }

    public int? CompanyId { get; set; }
    public DateTime? CompanyAnnualConfirmationDate { get; set; }
    public string CompanyCommercialRecord { get; set; }
    public string CompanyActivityCommercialType { get; set; }
    public string CompanySourceCommercialName { get; set; }
    public string CompanyNameEn { get; set; }
    public string CompanyNameAr { get; set; }
    public string CompanySSN { get; set; }

    public DateTime CreationDate { get; set; }

    public bool IsServiceSuspended { get; set; }
}
