namespace BranchBookingSystem.Data.Models.Requests
{
	public class UpdateAppointmentRequest
	{
		public long AppointmentId { get; set; }
		public DateTime AppointmentDate { get; set; }

		public TimeSpan AppointmentTime { get; set; }

		//public long? BranchId { get; set; }

		//public Customer Customer { get; set; }
	}
}
