
namespace BranchBookingSystem.Data.Models.Responses
{
	public class BookedAppointmentConfirmationResponse
	{
		public long AppointmentId { get; set; }
		public DateTime AppointmentDate { get; set; }
		public TimeSpan AppointmentTime { get; set; }
		public string BranchName { get; set; }
		public string Status { get; set; }
		public string Message { get; set; }

	}
}
