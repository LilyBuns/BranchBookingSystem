namespace BranchBookingSystem.Web.Models
{
	public class Appointment
	{
		public long AppointmentId { get; set; }
		public DateTime AppointmentDate { get; set; }

		public TimeSpan AppointmentTime { get; set; }

		public long BranchId { get; set; }
		public Branch Branch { get; set; }
		public Customer Customer { get; set; }

		public string Status { get; set; }

	}
}
