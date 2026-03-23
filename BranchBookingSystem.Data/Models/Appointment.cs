namespace BranchBookingSystem.Data.Models
{
	public  class Appointment
	{

		public long AppointmentId { get; set; }
		//public string Name { get; set; }
		//public string Email { get; set; }
		public long CustomerId { get; set; }
		public Customer Customer { get; set; }
		public long BranchId { get; set; }
		public Branch Branch { get; set; }
		public DateTime AppointmentDate { get; set; }
		public TimeSpan AppointmentTime { get; set; }
		public string Status { get; set; }

	}
}
