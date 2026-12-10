namespace eservice.integration.Nafath.Models;

public sealed class ResponseNafathSpRequestModel
{
    // success fields
    public string transId { get; set; }
    public string random { get; set; }

    // failuer fields
    public string Code { get; set; }
    public string RequestedURL { get; set; }
    public string Message { get; set; }
    public string Trace { get; set; }

    // custom fields
    public string MessageKey { get; set; }
}

/*
    {
    "Code": "400-B100",
    "RequestedURL": "https://www.iam.gov.sa/",
    "Message": "",
    "Trace": "2602271615242887806037"
}
 */
