
namespace BranchBookingSystem.Web.Pages.Appointments
{
	public class AppointmentBookingModel : PageModel
	{
		private readonly HttpClient _client;

		private readonly IBookingApiService _bookingApiService;
		//private readonly IMemoryCache _cache;

		public AppointmentBookingModel(IHttpClientFactory factory, IBookingApiService bookingApiService)
		{
			_client = factory.CreateClient();
			_bookingApiService = bookingApiService;
		}

		[BindProperty]
		public AppointmentBookingViewModel Booking { get; set; }
		public bool BookingConfirmed { get; set; }

		public string BookedBanch { get; set; }

		public DateTime BookedDate { get; set; }

		public TimeSpan BookedTime { get; set; }

		public List<SelectListItem> TimeSlots { get; set; } = new();

		public string Message { get; set; }

		public void OnGet() { }

		public async Task<IActionResult> OnPost()
		{
			if (!ModelState.IsValid)
			{
				return Page();
			}

			var result = await _bookingApiService.CreateAppointment(Booking);

			if (result == null)
			{
				ModelState.AddModelError("", "Failed to book appointment");
				return Page();
			}

			return RedirectToPage("/Appointments/BookingConfirmation", result);

		}
	}
}
