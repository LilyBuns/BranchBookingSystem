
public class NotificationJob : IJob
{
	private readonly AppointmentRepository _repo;
	private readonly ILogger<NotificationJob> _logger;

	public NotificationJob(AppointmentRepository repo, ILogger<NotificationJob> logger)
	{
		_repo = repo;
		_logger = logger;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		_logger.LogInformation("Notification job started at {time}", DateTime.UtcNow);

		var appointments = await _repo.GetPendingAppointments();

		foreach (var appt in appointments)
		{
			await SendNotification(appt);
			await _repo.MarkAppointmentsAsNotified(appt.AppointmentId);
		}
	}

	private async Task SendNotification(Appointment appt)
	{
		Console.WriteLine($"Reminder: {appt.AppointmentDate} at {appt.AppointmentTime}");
		await Task.CompletedTask;
	}
}