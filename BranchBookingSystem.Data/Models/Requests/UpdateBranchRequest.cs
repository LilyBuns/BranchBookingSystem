namespace BranchBookingSystem.Data.Models.Requests
{
	public class UpdateBranchRequest
	{
		public long BranchId { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Address { get; set; }
		public string? City { get; set; }
		public string? PostalCode { get; set; }
		public string? Phone { get; set; }
		public bool Active { get; set; }
	}
}
