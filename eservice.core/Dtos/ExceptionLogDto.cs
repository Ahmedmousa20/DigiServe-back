namespace core.Dtos
{
    public class ExceptionLogDto
    {
        public string Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string ExceptionType { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; } = default!;
        public string InnerExceptionMessage { get; set; }
        public string RequestPath { get; set; }
        public string UserId { get; set; }
    }
}
