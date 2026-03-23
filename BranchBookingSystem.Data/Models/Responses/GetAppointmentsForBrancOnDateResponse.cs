namespace BranchBookingSystem.Data.Models.Responses
{
	public class GetAppointmentsForBrancOnDateResponse
	{
		public DateTime AppointmentDate { get; set; }

		public TimeSpan AppointmentTime { get; set; }

		public long BranchId { get; set; }

		public Customer Customer { get; set; }
	}
}
