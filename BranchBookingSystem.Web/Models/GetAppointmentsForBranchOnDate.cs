namespace BranchBookingSystem.Web.Models
{
	public class GetAppointmentsForBranchOnDate
	{
		public int AppointmentID { get; set; }

		public Customer Customer { get; set; }
		public DateTime AppointmentDate { get; set; }
		public TimeSpan AppointmentTime { get; set; }
		public string Status { get; set; }
	}
}
