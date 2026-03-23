

namespace BranchBookingSystem.Web.Pages.Admin.Appointments
{
	public class EditModel : PageModel
	{
		private readonly HttpClient _httpClient;
		private readonly IBookingApiService _bookingApiService;
		public Appointment Appointment { get; set; }

		public EditModel(IHttpClientFactory factory, IBookingApiService bookingApiService)
		{
			_httpClient = factory.CreateClient();
			_bookingApiService = bookingApiService;
		}

		public async Task OnGet(long id)
		{
			var result = await _bookingApiService.GetAppointmentById(id);

			if (result != null)
			{
				Appointment = result;
			}
			else
			{               // Handle the case where the appointment was not found (e.g., show an error message)
				ModelState.AddModelError(string.Empty, "Appointment not found.");
				Appointment = new Appointment(); // Initialize with an empty appointment to avoid null reference issues
			}
		}

		public async Task<IActionResult> OnPostAsync()//(long id, TimeSpan time, string? status)
		{
	

			return RedirectToPage("/Admin/Appointments/AdminAppointments");
		}
	
	}
}