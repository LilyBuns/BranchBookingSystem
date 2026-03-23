
namespace BranchBookingSystem.Data.Repositories
{
	public class AppointmentRepository
	{
		private readonly DbConnectionFactory _factory;

		public AppointmentRepository(DbConnectionFactory factory)
		{
			_factory = factory;
		}

		public async Task<BookedAppointmentConfirmationResponse> InsertAppointment(AppointmentCreateRequest request)
		{
			using var conn = _factory.CreateConnection();

			var query = "sp_Appointment_Save";

			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@AppointmentDate", SqlDbType.Date).Value = request.AppointmentDate.Date;
			cmd.Parameters.AddWithValue("@AppointmentTime", SqlDbType.Time).Value = request.AppointmentTime;
			cmd.Parameters.AddWithValue("@FirstName", SqlDbType.VarChar).Value = request.Customer.FirstName;
			cmd.Parameters.AddWithValue("@LastName", SqlDbType.VarChar).Value = request.Customer.LastName;
			cmd.Parameters.AddWithValue("@Email", SqlDbType.VarChar).Value = request.Customer.Email;
			cmd.Parameters.AddWithValue("@PhoneNumber", SqlDbType.VarChar).Value = request.Customer.PhoneNumber;
			cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = request.BranchId;

			await conn.OpenAsync();

			using var reader = await cmd.ExecuteReaderAsync();

			if (await reader.ReadAsync())
			{
				return new BookedAppointmentConfirmationResponse
				{
					AppointmentId = reader.GetInt32(reader.GetOrdinal("AppointmentId")),
					AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
					AppointmentTime = reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")),
					BranchName = reader.GetString(reader.GetOrdinal("BranchName")),
					Status = reader.GetString(reader.GetOrdinal("Status")),
					Message = reader.GetString(reader.GetOrdinal("Message"))
				};
			}
			return null;
		}

		public async Task<int> UpdateStatus(int id, string status)
		{
			using var conn = _factory.CreateConnection();

			var query = "sp_AppointmentStatus_Update";

			using var cmd =
				new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@AppointmentID", id);
			cmd.Parameters.AddWithValue("@Status", status);

			await conn.OpenAsync();

			return await cmd.ExecuteNonQueryAsync();
		}

		public async Task<List<Appointment>> GetAppointments(DateTime appointmentDate, long branchId)
		{
			var appointmentList = new List<Appointment>();

			try
			{
				using var conn = _factory.CreateConnection();

				var query = "usp_GetAppointments";

				using var cmd = new SqlCommand(query, conn);

				cmd.CommandType = CommandType.StoredProcedure;
				await conn.OpenAsync();

				cmd.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = appointmentDate.Date;
				cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = branchId;

				using var reader = await cmd.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					appointmentList.Add(new Appointment
					{
						AppointmentId = reader.GetInt64(reader.GetOrdinal("AppointmentId")),
						AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
						AppointmentTime = reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")),
						Status = reader.GetString(reader.GetOrdinal("Status")),
						CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
						BranchId = reader.GetInt64(reader.GetOrdinal("BranchId")),
						Customer = new Customer
						{
							FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
							LastName = reader.GetString(reader.GetOrdinal("LastName")),
							PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
							Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
						},
						Branch = new Branch
						{
							Name = reader.GetString(reader.GetOrdinal("Name")),
							Address = reader.GetString(reader.GetOrdinal("Address")),
							City = reader.GetString(reader.GetOrdinal("City")),
							PostalCode = reader.GetString(reader.GetOrdinal("PostalCode")),
							Phone = reader.GetString(reader.GetOrdinal("Phone"))
						}
					});
				}
			}
			catch (Exception ex)
			{
				// Log exception
				//return StatusCode(500, "Error retrieving booking slots.");
			}

			return appointmentList;
		}

		
		public async Task<Appointment> GetAppointmentById(long appointmentId)
		{
			var appointment = new Appointment();

			try
			{
				using var conn = _factory.CreateConnection();

				var query = "usp_GetAppointmentById";

				using var cmd = new SqlCommand(query, conn);

				cmd.CommandType = CommandType.StoredProcedure;
				await conn.OpenAsync();

				cmd.Parameters.AddWithValue("@AppointmentId", SqlDbType.BigInt).Value = appointmentId;

				using var reader = await cmd.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					appointment = new Appointment
					{
						AppointmentId = reader.GetInt64(reader.GetOrdinal("AppointmentId")),
						AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
						AppointmentTime = reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")),
						Status = reader.GetString(reader.GetOrdinal("Status")),
						CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
						BranchId = reader.GetInt64(reader.GetOrdinal("BranchId")),
						Customer = new Customer
						{
							FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
							LastName = reader.GetString(reader.GetOrdinal("LastName")),
							PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
							Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"))
						},
						Branch = new Branch
						{
							Name = reader.GetString(reader.GetOrdinal("Name")),
							Address = reader.GetString(reader.GetOrdinal("Address")),
							City = reader.GetString(reader.GetOrdinal("City")),
							PostalCode = reader.GetString(reader.GetOrdinal("PostalCode")),
							Phone = reader.GetString(reader.GetOrdinal("Phone"))
						}
					};
				}
			}
			catch (Exception ex)
			{
				// Log exception
				//return StatusCode(500, "Error retrieving booking slots.");
			}

			return appointment;
		}
		public async Task<List<Appointment>> GetPendingAppointments()
		{
			var appointmentList = new List<Appointment>();

			try
			{
				using var conn = _factory.CreateConnection();

				var query = "usp_GetPendingAppointments";

				using var cmd = new SqlCommand(query, conn);

				cmd.CommandType = CommandType.StoredProcedure;
				await conn.OpenAsync();

				using var reader = await cmd.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					appointmentList.Add(new Appointment
					{
						AppointmentId = reader.GetInt32(reader.GetOrdinal("AppointmentId")),
						AppointmentDate = reader.GetDateTime(reader.GetOrdinal("AppointmentDate")),
						AppointmentTime = reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")),
						Status = reader.GetString(reader.GetOrdinal("Status")),
						CustomerId = reader.GetInt64(reader.GetOrdinal("CustomerId")),
						BranchId = reader.GetInt64(reader.GetOrdinal("BranchId"))
					});
				}
			}
			catch (Exception ex)
			{
				// Log exception
				//return StatusCode(500, "Error retrieving booking slots.");
			}
	
			return appointmentList;
		}

		public async Task MarkAppointmentsAsNotified(long appointmentId)
		{
			using var conn = _factory.CreateConnection();

			var query = "sp_MarkAppointmentsAsNotified";

			using var cmd =
				new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@AppointmentID", appointmentId);

			await conn.OpenAsync();

			await cmd.ExecuteNonQueryAsync();

		}

		public async Task<int> UpdateAppointment(int id, DateTime date, TimeSpan time)
		{
			using var conn = _factory.CreateConnection();

			var query = "usp_Appointment_Update";

			using var cmd =
				new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@AppointmentID", id);
			cmd.Parameters.AddWithValue("@AppointmentDate", date);
			cmd.Parameters.AddWithValue("@AppointmentTime", time);

			await conn.OpenAsync();

			return await cmd.ExecuteNonQueryAsync();
		}
		public async Task<List<TimeSpan>> GetBranchBookedTimeSlots(DateTime appointmentDate, long branchId)
		{

			var slots = new List<TimeSpan>();
			try
			{
				using var conn = _factory.CreateConnection();

				var query = "usp_GetBranchBookedTimeSlots";

				using var cmd = new SqlCommand(query, conn);

				cmd.CommandType = CommandType.StoredProcedure;
				await conn.OpenAsync();

				cmd.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = appointmentDate.Date;
				cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = branchId;

				using var reader = await cmd.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					slots.Add(reader.GetTimeSpan(reader.GetOrdinal("AppointmentTime")));
				}
			}
			catch (Exception ex)
			{
				// Log exception
				//return StatusCode(500, "Error retrieving booking slots.");
			}
			return slots;
		}

	}
}
