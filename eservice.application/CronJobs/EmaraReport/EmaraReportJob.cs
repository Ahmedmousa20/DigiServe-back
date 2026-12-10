using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Services.Logging;

namespace services.CronJobs.EmaraReport;

/// <summary>
/// تقرير الإمارة اليومي: يرسل بالبريد ملف Excel بالفعاليات الجديدة التي صدر ترخيصها خلال آخر 24 ساعة
/// (من وقت القطع أمس إلى وقت القطع اليوم بتوقيت المملكة - الساعة والدقيقة من الإعدادات) إلى القائمة المحددة في الإعدادات.
/// </summary>
[DisallowConcurrentExecution]
public sealed class EmaraReportJob(IServiceScopeFactory serviceScopeFactory, ILogger<EmaraReportJob> logger) : IJob
{
    private static readonly JobKey JobKey = new(nameof(EmaraReportJob));
    private static readonly TriggerKey TriggerKey = new($"{nameof(EmaraReportJob)}Trigger");

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var reportService = scope.ServiceProvider.GetRequiredService<IEmaraReportService>();
            var options = reportService.Options;

            if (!options.Enabled)
                return;

            if (options.Recipients.Length == 0)
            {
                logger.LogWarning("Emara report skipped: {Section}:Recipients is empty.", EmaraReportOptions.SectionName);
                return;
            }

            // The scheduled fire time, not "now", fixes the window, so a run delayed by a restart still reports the
            // day that just closed.
            var window = EmaraReportWindow.EndingAt(
                context.ScheduledFireTimeUtc?.UtcDateTime ?? DateTime.UtcNow,
                options.CutOffTime
            );

            var report = await reportService.BuildAsync(window, context.CancellationToken);
            var sent = await reportService.SendAsync(report);

            if (sent)
                logger.LogInformation(
                    "Emara report {FileName} sent to {Recipients} with {Count} event(s).",
                    report.FileName,
                    string.Join(", ", options.Recipients),
                    report.Rows.Count
                );
            else
                logger.LogError("Emara report {FileName} could not be sent.", report.FileName);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Emara report job failed.");
            await TryLogExceptionAsync(exception);
        }
    }

    /// <summary>
    /// Schedules the daily run at the configured cut-off time (CutOffHour:CutOffMinute), Saudi time. Called once at
    /// startup; a changed hour or minute replaces the stored schedule on the next restart. The Quartz store
    /// is persistent, so an unchanged schedule is left as it is - replacing it would drop a run missed while the
    /// application was down, which Quartz otherwise fires on start.
    /// </summary>
    public static async Task StartTrigger(ISchedulerFactory schedulerFactory, IConfiguration configuration)
    {
        var options = EmaraReportOptions.Read(configuration);
        // second, minute, hour, every day
        var cronExpression = $"0 {options.CutOffMinute} {options.CutOffHour} * * ?";
        var timeZone = EmaraReportWindow.SaudiTimeZone;
        var scheduler = await schedulerFactory.GetScheduler();

        if (
            await scheduler.GetTrigger(TriggerKey) is ICronTrigger existing
            && existing.CronExpressionString == cronExpression
            && existing.TimeZone.Id == timeZone.Id
        )
            return;

        var jobDetail = JobBuilder.Create<EmaraReportJob>().WithIdentity(JobKey).Build();

        var trigger = TriggerBuilder
            .Create()
            .WithIdentity(TriggerKey)
            .ForJob(JobKey)
            .WithCronSchedule(cronExpression, x => x.InTimeZone(timeZone).WithMisfireHandlingInstructionFireAndProceed())
            .Build();

        await scheduler.ScheduleJob(jobDetail, [trigger], replace: true);
    }

    private async Task TryLogExceptionAsync(Exception exception)
    {
        try
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            await scope
                .ServiceProvider.GetRequiredService<IExceptionLoggingService>()
                .LogExceptionAsync(exception, nameof(EmaraReportJob));
        }
        catch
        {
            // logging must not fail the job
        }
    }
}
