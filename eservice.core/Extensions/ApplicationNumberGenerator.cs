using static core.Enum.Enum;

public static class ApplicationNumberGenerator
{
    public static string GetPrefix(
        this ServiceType serviceType,
        ApplicationProcessType applicationProcessType,
        LocationCategory? locationCategory
    )
    {
        return applicationProcessType switch
        {
            ApplicationProcessType.New => serviceType switch
            {
                ServiceType.Commercial => "CM",
                ServiceType.Exhibition => "PI",
                ServiceType.Gathering or ServiceType.Workshop or ServiceType.Internship => "MW",
                ServiceType.Lecture => "ML",
                ServiceType.Consumptive => locationCategory switch
                {
                    LocationCategory.Hotels
                    or LocationCategory.CentersExhibitionsAndConferences
                    or LocationCategory.IndependentMeetingRooms
                    or LocationCategory.CommercialCenters
                    or LocationCategory.EventHalls => "CP",
                    LocationCategory.Tent or LocationCategory.OpenPlace => "CT",
                    _ => "CT",
                },
                ServiceType.Employment => "UP",
                ServiceType.Awareness => "UR",
                ServiceType.Auction => "CR",
                ServiceType.Seminar
                or ServiceType.Forum
                or ServiceType.AccompanyingCommercial
                or ServiceType.AccompanyingConsumptive
                or ServiceType.Conference => "CFS",
                ServiceType.Informative => "PI",
                ServiceType.Charitable => "CH",
                _ => throw new ArgumentOutOfRangeException(nameof(serviceType), serviceType, "Unknown service type"),
            },
            ApplicationProcessType.Modification => "UR",
            ApplicationProcessType.Cancellation => "CR",
            ApplicationProcessType.VisaAttestation => "VR",
            _ => throw new ArgumentOutOfRangeException(
                nameof(applicationProcessType),
                applicationProcessType,
                "Unknown application process type"
            ),
        };
    }
}
