

namespace BranchBookingSystem.Worker.Extensions
{
	public static class ServiceExtension
	{
		public static IServiceCollection ConfigureQuartzJobs(this IServiceCollection services, IConfiguration configuration)
		{
			var workloads = configuration.GetSection("Workloads").Get<List<Workload>>();

			var enabledWorkloads = workloads?.FindAll(x => x.Enabled);

			foreach (var workload in enabledWorkloads)
			{
				if (workload.Name == WorkloadTypes.NotificationJob.Description())
				{
					services.AddQuartz(q =>
					{
						q.AddQuartzJobAndTrigger<NotificationJob>(c =>
						{
							c.TimeZoneInfo = TimeZoneInfo.Local;
							c.CronExpression = workload.CronScheduleExpression;
						}, services);
					});
				}
			}

			if (enabledWorkloads.Any())
				services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

			return services;
		}



		[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one ", Justification = "<Pending>")]
		public static void AddQuartzJobAndTrigger<T>(this IServiceCollectionQuartzConfigurator quartz, Action<IScheduleConfig<T>> options, IServiceCollection services) where T : IJob
		{
			if (options == null)
			{
				throw new ArgumentNullException(nameof(options), @"Please provide Schedule Configuration");
			}

			var config = new ScheduleConfig<T>();

			options.Invoke(config);

			string jobName = typeof(T).Name;

			var cronSchedule = config.CronExpression;

			if (string.IsNullOrWhiteSpace(config.CronExpression))
			{
				throw new ArgumentNullException(nameof(ScheduleConfig<T>.CronExpression), @"Empty Cron expression is not allowed.");
			}

			services.AddSingleton<IScheduleConfig<T>>(config);

			var jobKey = new JobKey(jobName);

			quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

			quartz.AddTrigger(opts => opts
				.WithIdentity($"{jobName}-trigger")
				.WithCronSchedule(cronSchedule)
				.ForJob(jobKey)
			);
		}
	}
	
}
