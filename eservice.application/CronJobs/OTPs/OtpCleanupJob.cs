using infra.Repository.Modules.Setting.Otps;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace services.CronJobs.OTPs;

public sealed class OtpCleanupJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
            var otpRepository = asyncScope.ServiceProvider.GetRequiredService<IOtpRepository>();
            await otpRepository.CleanUpOtpsAsync(DateTime.UtcNow.Date, context.CancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    public static async Task StartTrigger(ISchedulerFactory schedulerFactory)
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(nameof(OTPs.OtpCleanupJob));

        var jobDetail = JobBuilder.Create<OTPs.OtpCleanupJob>().WithIdentity(jobKey).Build();

        var trigger = TriggerBuilder
            .Create()
            .ForJob(jobKey)
            .WithDailyTimeIntervalSchedule(x =>
                x.StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0)).WithIntervalInHours(24).OnEveryDay()
            )
            .Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
