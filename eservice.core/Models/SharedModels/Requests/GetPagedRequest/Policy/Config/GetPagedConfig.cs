using services.Extensions.GetPaged.Policy;

namespace core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;

public class GetPagedConfig : IGetPagedFieldPolicy
{
    public List<string>? AllowedFilterFields =>
        new() { "id", "fkWorkshopId", "editResone", "fkRegionId", "fkCityId", "requestNumber" };

    public List<string>? AllowedSortFields => new() { "id", "requestNumber", "issueDateGregorian", "dueDateGregorian" };

    public List<string>? AllowedSelectFields =>
        new()
        {
            "id",
            "fkWorkshopId",
            "requestNumber",
            "fkRegionId",
            "fkCityId",
            "fkLocationCategoryId",
            "fkLocationId",
            "numberRegions",
            "amountOfRentedArea",
            "issueDateGregorian",
            "dueDateGregorian",
            "issueAppointment",
            "dueAppointment",
            "note",
            "editReason",
            "externalNote",
            "conditionsAndTermsApproval",
            "financialFeesApproval",
            "informationCorrectApproval",
            "isDateChanged",
            "isPlaceChanged",
            "Lookup",
            "Service",
            "region",
            "city",
            "receptionArea",
            "parkingNumber",
            "totalArea",
            "nameAr",
            "nameEn",
            "shortName",
            "cityName",
            "regionName",
            "street",
            "neighborhood",
            "locationDescription",
            "locationLink",
            "FKHallId",
            "halls",
            "eventVenueSpace",
            "amountOfRentedSpace",
            "ParentRequestNumber",
            "CancellationReason",
            "AttachmentUrl",
            "LectureDate",
            "EditReason"
        };

    public List<string>? AllowedIncludeFields =>
        new() { "WorkshopModificationHalls.FKHallId", "WorkshopModificationHalls.FKWorkshopModificationId" };

    public List<string>? AllowedRootColumns =>
        new() { "id", "fkWorkshopId", "requestNumber", "editResone", "numberRegions" };
}
