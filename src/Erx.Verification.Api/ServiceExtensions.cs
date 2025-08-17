using Microsoft.Extensions.Configuration;
using Quartz;
using System;

namespace Erx.Verification.Api
{
    public static class ServiceExtensions
    {
        public static void AddPepListSchedule<T>(this IServiceCollectionQuartzConfigurator quartz, IConfiguration config) where T : IJob
        {
            var isPepListScheduleEnabled = bool.TryParse(config["PepListSchedule:Enabled"], out var e) && e;
            if (!isPepListScheduleEnabled) return;

            // Use the name of the IJob as the appsettings.json key
            var jobName = typeof(T).Name;

            // Try and load the schedule from configuration
            var configKey = $"PepListSchedule:{jobName}";
            var cronSchedule = config[configKey];

            // Some minor validation
            if (string.IsNullOrEmpty(cronSchedule))
            {
                throw new Exception($"No Quartz.NET Cron schedule found for job in configuration at {configKey}");
            }

            // register the job as before
            var jobKey = JobKey.Create(jobName);
            quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

            quartz.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity(jobName + "-trigger")
                    .WithCronSchedule(cronSchedule) // use the schedule from configuration
            );
        }

        public static void AddPassportMatchSchedule<T>(this IServiceCollectionQuartzConfigurator quartz, IConfiguration config) where T : IJob
        {
            var isPassportValidatScheduleEnabled = bool.TryParse(config["PassportValidateSchedule:Enabled"], out var e) && e;
            if (!isPassportValidatScheduleEnabled) return;

            // Use the name of the IJob as the appsettings.json key
            var jobName = typeof(T).Name;

            // Try and load the schedule from configuration
            var configKey = $"PassportValidateSchedule:{jobName}";
            var cronSchedule = config[configKey];

            // Some minor validation
            if (string.IsNullOrEmpty(cronSchedule))
            {
                throw new Exception($"No Quartz.NET Cron schedule found for job in configuration at {configKey}");
            }

            // register the job as before
            var jobKey = JobKey.Create(jobName);
            quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

            quartz.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity(jobName + "-trigger")
                    .WithCronSchedule(cronSchedule) // use the schedule from configuration
            );
        }
    }
}
