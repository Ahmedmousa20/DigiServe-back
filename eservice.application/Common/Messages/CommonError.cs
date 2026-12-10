namespace eservice.application.Common.Messages;

public class CommonError
{
    public string message { get; set; }
    public int status { get; set; }

    public CommonError(string message, int status)
    {
        this.message = message;
        this.status = status;
    }

    public override string ToString()
    {
        return $"{{ \"statusCode\": {status}, \"Message\": \"{message}\" }}";
    }
}
