using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace core.Models.Orders;

public class LinkedAcccountUserProfile : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public int? ManagerId { get; set; }

    [StringLength(600)]
    public string? FullNameEn { get; set; }

    [StringLength(600)]
    public string? FullNameAr { get; set; }

    [StringLength(250)]
    public string PhoneNumber { get; set; }

    [StringLength(250)]
    public string? NationalId { get; set; }

    [StringLength(250)]
    public string Email { get; set; }

    public int? NationalityId { get; set; }

    public DateTime BirthDate { get; set; }
    public int? GenderId { get; set; }
    public int EducationLevelId { get; set; }
    public string? CityNameAr { get; set; }
    public string? CityNameEn { get; set; }
    public string? RegionNameAr { get; set; }
    public string? RegionNameEn { get; set; }
    public string? NationalityNameAr { get; set; }

    public string? NationalityNameEn { get; set; }
    public string? GenderNameAr { get; set; }
    public string? GenderNameEn { get; set; }

    public string? EducationLevelAr { get; set; }
    public string? EducationLevelEn { get; set; }
}
