

namespace BranchBookingSystem.Web.ViewModels
{
	public class AppointmentBookingViewModel
	{

		[Required(ErrorMessage = "Branch is required")]
		public int BranchId { get; set; }

		[Required(ErrorMessage = "Appointment date is required")]
		[DataType(DataType.Date)]
		public DateTime AppointmentDate { get; set; } //= DateTime.Today;

		[Required(ErrorMessage = "Appointment time is required")]
		[DataType(DataType.Time)]
		public TimeSpan AppointmentTime { get; set; }

		public Customer Customer { get; set; }
	}
}
