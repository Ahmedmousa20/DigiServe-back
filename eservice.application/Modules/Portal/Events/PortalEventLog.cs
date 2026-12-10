namespace services.Modules.Portal.Events;

internal static class PortalEventLog
{
    private const string LogFilePath = @"C:\Logs\TransferEventToPortal.log";

    public static async Task WriteAsync(string stage, string requestNumber, string details)
    {
        try
        {
            var directory = Path.GetDirectoryName(LogFilePath);

            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            await File.AppendAllTextAsync(
                LogFilePath,
                $"""
                ================================
                DATE: {DateTime.Now}

                STAGE:
                {stage}

                REQUEST NUMBER:
                {requestNumber}

                DETAILS:
                {details}

                ================================


                """
            );
        }
        catch
        {
            // ignored: the trail is diagnostic only
        }
    }
}
