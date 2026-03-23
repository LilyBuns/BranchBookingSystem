using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BranchBookingSystem.Web.Models
{
	public class BookedAppointmentConfirmation
	{
		public long AppointmentId { get; set; }
		public DateTime AppointmentDate { get; set; }
		public TimeSpan AppointmentTime { get; set; }
		public string BranchName { get; set; }
		public string Status { get; set; }
		public string Message { get; set; }

	}
}
