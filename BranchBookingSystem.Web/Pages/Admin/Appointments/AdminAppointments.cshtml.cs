

namespace BranchBookingSystem.Web.Pages.Admin.Appointments
{
	public class AdminAppointmentsModel : PageModel
	{
		private readonly HttpClient _httpClient;
		private readonly IBookingApiService _bookingApiService;

		[BindProperty]
		public List<Appointment> Appointments { get; set; } = new();

		[BindProperty]
		public Appointment Appointment { get; set; } = new();

		public List<Branch> Branches { get; set; } = new();

		[BindProperty(SupportsGet = true)]
		public DateTime SearchDate { get; set; }

		[BindProperty(SupportsGet = true)]
		public long BranchId { get; set; }

		public AdminAppointmentsModel(IHttpClientFactory httpClientFactory, IBookingApiService bookingApiService)
		{
			_httpClient = httpClientFactory.CreateClient();
			_bookingApiService = bookingApiService;
		}

		public async Task<IActionResult> OnGetAsync()
		{
			Branches = await _bookingApiService.GetBranches();

			if (Branches.Any())
			{
				BranchId = Branches.First().BranchId; // TO DO: set to the default branch logged on
			}

			if (SearchDate == default)
				SearchDate = DateTime.Today;

			var result = await _bookingApiService.GetAppointments(SearchDate, BranchId);

			if (result != null && result.Count > 0)
			{
				Appointments = result;

				Appointment = Appointments.FirstOrDefault();
				
			}
			else
			{
				Appointments = new List<Appointment>();

				Appointment = new Appointment();

			}
			return Page();
		}

		private long GetAdminBranchId()
		{
			// Example: extract from claims or session
			return int.Parse(User.FindFirst("BranchId")?.Value ?? "2");
		}
	}
}