
namespace BranchBookingSystem.Web.Services.Interfaces
{
	public interface IBookingApiService
	{
		//Task<BookedAppointmentConfirmation> CreateAppointment();
		//Task<BookedAppointmentConfirmation> UpdateAppointment();

		//Task<BookedAppointmentConfirmation> GetAppointment(long AppointmentId);

		Task<List<Appointment>> GetAppointments(DateTime date, long branchId);

		Task<Appointment> GetAppointmentById(long appointmentId);
		Task<List<Branch>> GetBranches();

		Task<BookedAppointmentConfirmation> CreateAppointment(AppointmentBookingViewModel booking);
		//Task<IActionResult> UpdateAppointment(long appointmentId, TimeSpan time, string? status);
		//Task<BookedAppointmentConfirmation> DeleteAppointment();

	}
}
