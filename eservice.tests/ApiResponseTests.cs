using Core.SharedModels.Response;

namespace eservice.tests;

/// <summary>
/// <see cref="ApiResponse{T}"/> is the shape every endpoint returns and both frontends
/// parse, so its contract is worth pinning down.
/// </summary>
public class ApiResponseTests
{
    [Fact]
    public void Success_carries_the_payload_and_no_error()
    {
        ApiResponse<string> response = ApiResponse<string>.Success("payload");

        Assert.Equal("payload", response.Data);
        Assert.Null(response.Error);
    }

    [Fact]
    public void Fail_carries_the_message_key_and_no_data()
    {
        ApiResponse<string> response = ApiResponse<string>.Fail("RESOURCE_NOT_FOUND");

        Assert.Null(response.Data);
        Assert.NotNull(response.Error);
        Assert.Equal("RESOURCE_NOT_FOUND", response.Error!.MessageKey);
    }

    [Fact]
    public void Fail_falls_back_to_the_key_when_no_default_message_is_given()
    {
        // The frontends localize MessageKey; Message is only the fallback text shown
        // when a key has no translation yet. It must never come back null.
        ApiResponse<string> response = ApiResponse<string>.Fail("SOME_KEY");

        Assert.Equal("SOME_KEY", response.Error!.Message);
    }

    [Fact]
    public void Fail_keeps_the_default_message_separate_from_the_key()
    {
        ApiResponse<string> response = ApiResponse<string>.Fail(
            "VENUE_NOT_AVAILABLE",
            "The selected venue is already booked."
        );

        Assert.Equal("VENUE_NOT_AVAILABLE", response.Error!.MessageKey);
        Assert.Equal("The selected venue is already booked.", response.Error.Message);
    }

    [Fact]
    public void Fail_surfaces_field_level_details()
    {
        Dictionary<string, string[]> details = new()
        {
            ["startDate"] = ["START_DATE_IN_PAST"],
        };

        ApiResponse<string> response = ApiResponse<string>.Fail("BAD_REQUEST", null, details);

        Assert.NotNull(response.Error!.Details);
        Assert.Equal("START_DATE_IN_PAST", response.Error.Details!["startDate"][0]);
    }
}
