using Core.Entities;

namespace Core.Models.Admin.Master;

public class TermsAndConditionsModel : TransactionEntityBaseWithoutReleations
{
    public string Address { get; set; }
    public string AddressAr { get; set; }
    public string Descreption { get; set; }
    public string DescreptionAr { get; set; }
    public bool IsActive { get; set; }
}
