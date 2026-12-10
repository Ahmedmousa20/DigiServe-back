using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;

[Table(nameof(ExternalSpeaker), Schema = "Service")]
public class ExternalSpeaker : TransactionEntityBase
{
    public string RequestNumber { get; set; }

    [MaxLength(200)]
    public string FullNameAr { get; set; } = default!;

    [MaxLength(200)]
    public string? FullNameEn { get; set; }

    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(10)]
    public string? CountryCodeNumber { get; set; }

    public int FkNationalityId { get; set; }
    public int FkDocumentTypeId { get; set; }

    public int FkCountryId { get; set; } // 13 in lookupType

    [MaxLength(50)]
    public string? DocumentNumber { get; set; }

    //public bool HasSpeaker { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [ForeignKey(nameof(FkNationalityId))]
    public LookUp Nationality { get; set; } = default!;

    [ForeignKey(nameof(FkCountryId))]
    public LookUp Country { get; set; } = default!;

    [ForeignKey(nameof(FkDocumentTypeId))]
    public EnumValue DocumentType { get; set; } = default!;
}
