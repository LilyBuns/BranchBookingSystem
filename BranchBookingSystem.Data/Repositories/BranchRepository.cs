
namespace BranchBookingSystem.Data.Repositories
{
	public class BranchRepository
	{
		private readonly DbConnectionFactory _factory;

		public BranchRepository(DbConnectionFactory factory)
		{
			_factory = factory;
		}

		public async Task<Branch> GetBranchById(long branchId)
		{

			var query = "usp_Branch_Read_By_Id";

			using var conn = _factory.CreateConnection();
			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			await conn.OpenAsync();

			cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = branchId;

			var result = new Branch();

			var reader = await cmd.ExecuteReaderAsync();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					result.BranchId = reader.GetInt32("BranchId");
					result.UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate"));
					result.Active = reader.GetBoolean("Active");
				}
			}
			return result;
		}

		public async Task<List<Branch>> GetBranches()
		{

			var branchList = new List<Branch>();
			var query = "usp_Branch_ReadAll";

			using var conn = _factory.CreateConnection();
			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			await conn.OpenAsync();

			var reader = await cmd.ExecuteReaderAsync();

			while (reader.Read())
			{
				branchList.Add(new Branch
				{
					BranchId = reader.GetInt64("BranchId"),
					Name = reader.GetString("Name"),
					Address = reader.GetString("Address"),
					City = reader.GetString("City"),
					PostalCode = reader.GetString("PostalCode"),
					Phone = reader.GetString("Phone"),
					CreateDate = reader.GetDateTime("CreateDate"),
					UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate"))
				});
			}
			return branchList;
		}

		public async Task<AddBranchResponse> AddBranch(AddBranchRequest request)
		{
			var query = "usp_Branch_Save";

			using var conn = _factory.CreateConnection();
			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@Name", SqlDbType.VarChar).Value = request.Name;
			cmd.Parameters.AddWithValue("@Address", SqlDbType.Time).Value = request.Address;
			cmd.Parameters.AddWithValue("@City", SqlDbType.VarChar).Value = request.City;
			cmd.Parameters.AddWithValue("@PostalCode", SqlDbType.VarChar).Value = request.PostalCode;
			cmd.Parameters.AddWithValue("@Phone", SqlDbType.VarChar).Value = request.Phone;
			cmd.Parameters.AddWithValue("@Active", SqlDbType.Bit).Value = request.Active;

			await conn.OpenAsync();

			var result = new AddBranchResponse();

			var reader = await cmd.ExecuteReaderAsync();

			while (reader.Read())
			{
				result.BranchId = reader.GetInt64("BranchId");
				result.Name = reader.GetString("Name");
				result.Address = reader.GetString("Address");
				result.City = reader.GetString("City");
				result.PostalCode = reader.GetString("PostalCode");
				result.Phone = reader.GetString("Phone");
				result.Active = reader.GetBoolean("Active");
			}
			return result;
		}

		public async Task<UpdateBranchStatusResponse> UpdateBranchStatus(UpdateBranchStatusRequest request)
		{
			var query = "usp_Branch_Status_Update";

			using var conn = _factory.CreateConnection();
			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			await conn.OpenAsync();

			cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = request.BranchId;
			cmd.Parameters.AddWithValue("@Active", SqlDbType.BigInt).Value = request.Active;

			var result = new UpdateBranchStatusResponse();

			var reader = await cmd.ExecuteReaderAsync();

			while (reader.Read())
			{
				result.BranchId = reader.GetInt32("BranchId");
				result.UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate"));
				result.Active = reader.GetBoolean("Active");
			}
			return result;
		}

		public async Task<UpdateBranchResponse> UpdateBranch(UpdateBranchRequest request)
		{
			var query = "usp_Branch_Update";

			using var conn = _factory.CreateConnection();
			using var cmd = new SqlCommand(query, conn);

			cmd.CommandType = CommandType.StoredProcedure;

			cmd.Parameters.AddWithValue("@BranchId", SqlDbType.BigInt).Value = request.BranchId;
			cmd.Parameters.AddWithValue("@Name", SqlDbType.VarChar).Value = request.Name;
			cmd.Parameters.AddWithValue("@Address", SqlDbType.Time).Value = request.Address;
			cmd.Parameters.AddWithValue("@City", SqlDbType.VarChar).Value = request.City;
			cmd.Parameters.AddWithValue("@PostalCode", SqlDbType.VarChar).Value = request.PostalCode;
			cmd.Parameters.AddWithValue("@Phone", SqlDbType.VarChar).Value = request.Phone;
			cmd.Parameters.AddWithValue("@Active", SqlDbType.Bit).Value = request.Active;

			await conn.OpenAsync();

			var result = new UpdateBranchResponse();

			var reader = await cmd.ExecuteReaderAsync();

			while (reader.Read())
			{
				result.BranchId = reader.GetInt32("BranchId");
				result.Name = reader.GetString("Name");
				result.Address = reader.GetString("Address");
				result.City = reader.GetString("City");
				result.PostalCode = reader.GetString("PostalCode");
				result.Phone = reader.GetString("Phone");
				result.Active = reader.GetBoolean("Active");
			}
			return result;
		}
	}
}