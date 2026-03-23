namespace BranchBookingSystem.Data.Models.Responses
{
	public class UpdateAppointmentResponse
	{
		public long AppointmentId { get; set; }
		public long CustomerId { get; set; }
		public Customer Customer { get; set; }
		public long BranchId { get; set; }
		public Branch Branch { get; set; }
		public DateTime AppointmentDate { get; set; }
		public TimeSpan AppointmentTime { get; set; }
		public string Status { get; set; }
	}
}
