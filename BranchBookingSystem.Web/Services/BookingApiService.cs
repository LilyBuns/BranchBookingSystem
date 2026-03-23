

namespace BranchBookingSystem.Web.Services
{
	public class BookingApiService : IBookingApiService
	{
		private readonly HttpClient _httpClient;

		public BookingApiService(HttpClient http)
		{
			_httpClient = http;
		}
		public async Task<List<Appointment>> GetAppointments(DateTime date, long branchId)
		{
			var result = new List<Appointment>();
			try
			{
				var apiUrl = $"Appointment/GetBranchAppointments?appointmentDate={date}&branchId={branchId}";
				var response = await _httpClient.GetFromJsonAsync<List<Appointment>>(apiUrl);

				if(response != null)
				{
					result = response;
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
			return result;
		}

		public async Task<Appointment> GetAppointmentById(long appointmentId)
		{
			var result = new Appointment();
			try
			{
				var apiUrl = $"Appointment/GetAppointmentById?appointmentId={appointmentId}";
				var response = await _httpClient.GetFromJsonAsync<Appointment>(apiUrl);

				if (response != null)
				{
					result = response;
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
			return result;
		}

		public async Task<List<Branch>> GetBranches()
		{
			var result = new List<Branch>();
			try
			{
				var apiUrl = $"Branch/GetBranches";
				var response = await _httpClient.GetFromJsonAsync<List<Branch>>(apiUrl);
				if (response != null)
				{
					result = response;
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
			return result;

		}

		public async Task<BookedAppointmentConfirmation> CreateAppointment(AppointmentBookingViewModel booking)
		{
			var email = string.IsNullOrWhiteSpace(booking.Customer.Email) ? null : booking.Customer.Email;

			var request = new
			{
				booking.AppointmentDate,
				booking.AppointmentTime,
				Customer = new
				{
					booking.Customer.FirstName,
					booking.Customer.LastName,
					email,
					booking.Customer.PhoneNumber
				},
				booking.BranchId
			};

			//_httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
			var apiUrl = $"Appointment/CreateAppointment";

			var json = JsonSerializer.Serialize(request);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _httpClient.PostAsync(apiUrl, content);

			var responseBody = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				//TO DO:  Log responseBody for debugging
				return null;
			}

			//var result = await response.Content.ReadFromJsonAsync<BookedAppointmentConfirmation>();
			var result = JsonSerializer.Deserialize<BookedAppointmentConfirmation>(
			   responseBody,
			   new JsonSerializerOptions
			   {
				   PropertyNameCaseInsensitive = true
			   });

			return result;
		}

	}
}
