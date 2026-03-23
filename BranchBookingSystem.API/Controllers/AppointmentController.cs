
namespace BranchBookingSystem.API.Controllers
{
	[Route("api/v{version:apiVersion}/[controller]")]
	[ApiVersion("1.0")]
	[ApiController]
	[Produces("application/json")]
	public class AppointmentController : ControllerBase
	{

		private readonly AppointmentRepository _repo;
		private readonly TimeSlotSettings _timeslotSettings;
		public AppointmentController(AppointmentRepository repo, IOptions<TimeSlotSettings> options)
		{
			_repo = repo;
			_timeslotSettings = options.Value;
		}

		[HttpPost]
		[Route("CreateAppointment")]
		[SwaggerOperation(
		  Summary = "Creates a new appointment",
		  Description = "Creates a new appointment",
		  OperationId = "CreateAppointment",
		  Tags = new[] { "Appointment" })
		]
		public async Task<BookedAppointmentConfirmationResponse> CreateAppointment([FromBody] AppointmentCreateRequest request)
		{
			return await _repo.InsertAppointment(request);

		}

		[HttpPut]
		[Route("CancelAppointment")]
		[SwaggerOperation(
		  Summary = "Cancel an appointment",
		  Description = "Cancel an appointment",
		  OperationId = "CancelAppointment",
		  Tags = new[] { "Appointment" })
		]
		public async Task<IActionResult> CancelAppointment(int id)
		{
			var rowsAffected = await _repo.UpdateStatus(id, "Cancelled");

			if (rowsAffected == 0)
				return NotFound();

			return Ok(new { message = "Status Updated successfully" });
		}

		[HttpPut]
		[Route("UpdateAppointment")]
		[SwaggerOperation(
		  Summary = "Update an appointment",
		  Description = "Update an appointment",
		  OperationId = "UpdateAppointment",
		  Tags = new[] { "Appointment" })
		]
		public async Task<IActionResult> UpdateAppointment(int id, DateTime date, TimeSpan time)
		{
			var rowsAffected = await _repo.UpdateAppointment(id, date, time);

			if (rowsAffected == 0)
				return NotFound();

			return Ok(new { message = "Appointment Updated successfully" });
		}

		[HttpGet]
		[Route("GetBranchAvailableTimeSlots")]
		[SwaggerOperation(
		  Summary = "Get all available timeslots on today",
		  Description = "Get all available timeslots on today",
		  OperationId = "GetBranchAvailableTimeSlots",
		  Tags = new[] { "Appointment" })
		]
		public async Task<IActionResult> GetBranchAvailableTimeSlots(DateTime appointmentDate, long branchId)
		{
			var allSlots = GetAvailableSlots(appointmentDate).ToList();
			
			var bookedSlots =  await _repo.GetBranchBookedTimeSlots(appointmentDate, branchId);

			var availableSlots = allSlots.Except(bookedSlots).ToList();

			var result = availableSlots
		   .Select(t => t.ToString(@"hh\:mm"))
		   .ToList();

			return Ok(result);
		}


		[HttpGet]
		[Route("GetBranchAppointments")]
		[SwaggerOperation(
		  Summary = "Get all branch booked appointment for today",
		  Description = "Get all branch booked appointment for today",
		  OperationId = "GetBranchAppointments",
		  Tags = new[] { "Appointment" })
		]
		public async Task<List<Appointment>> GetBranchAppointments(DateTime appointmentDate, long branchId)
		{

			var appointments = await _repo.GetAppointments(appointmentDate, branchId);

			return appointments;	
		}

		[HttpGet]
		[Route("GetAppointmentById")]
		[SwaggerOperation(
		  Summary = "Get appointment by Id",
		  Description = "Get appointment by Id",
		  OperationId = "GetAppoitnmentById",
		  Tags = new[] { "Appointment" })
		]
		public async Task<Appointment> GetAppointmentById(long appointmentId)
		{

			var appointment = await _repo.GetAppointmentById(appointmentId);

			return appointment;
		}


		private List<TimeSpan> GetAvailableSlots(DateTime appointmentDate)
		{
			var allSlots = _timeslotSettings.TimeSlots.Select(s => TimeSpan.Parse(s)).ToList();

			var today = DateTime.Today;
			var now = DateTime.Now.TimeOfDay;

			if (appointmentDate == today)
			{
				allSlots = allSlots.Where(slot => slot > now).ToList();
			}

			return allSlots;
		}

	}
}

