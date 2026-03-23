

namespace BranchBookingSystem.Web.Pages.Appointments
{
    public class BookingConfirmationModel : PageModel
    {
        public BookedAppointmentConfirmation confirmation { get; set; }
		public IActionResult OnGet(BookedAppointmentConfirmation confirmation)
        {

			confirmation = confirmation ?? new BookedAppointmentConfirmation
			{
				AppointmentId = 0,
				AppointmentDate = DateTime.Now,
				AppointmentTime = TimeSpan.Zero,
				BranchName = string.Empty,
				Status = "Unknown",
				Message = "No confirmation details available."
			};

			this.confirmation = confirmation;
			return Page();
		}
    }
}
