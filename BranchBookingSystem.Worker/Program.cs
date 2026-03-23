//using BranchBookingSystem.Worker;

//var builder = Host.CreateApplicationBuilder(args);
//builder.Services.AddHostedService<NotificationWorker>();

//var host = builder.Build();
//host.Run();

using Quartz;
using BranchBookingSystem.Data.Repositories;
using BranchBookingSystem.Worker.Extensions;
using Microsoft.Extensions.Configuration;
using BranchBookingSystem.Data.Database;

var builder = Host.CreateDefaultBuilder(args)
	.ConfigureServices((context, services) =>
	{
		var configuration = context.Configuration;
		// Register your repository
		services.AddScoped<AppointmentRepository>();
		services.AddScoped<DbConnectionFactory>();

		services.ConfigureQuartzJobs(configuration);

		//// Register Quartz
		//services.AddQuartz(q =>
		//{
		//	var jobKey = new JobKey("NotificationJob");

		//	// Register the job
		//	q.AddJob<NotificationJob>(opts => opts.WithIdentity(jobKey));

		//	// Register the trigger (cron schedule)
		//	q.AddTrigger(opts => opts
		//		.ForJob(jobKey)
		//		.WithIdentity("NotificationJob-trigger")
		//		.WithCronSchedule("0 */1 * ? * *")); // every 1 minute
		//});

		// Hosted service that runs Quartz
		//services.AddQuartzHostedService(q =>
		//{
		//	q.WaitForJobsToComplete = true;
		//});
	});

await builder.RunConsoleAsync();
