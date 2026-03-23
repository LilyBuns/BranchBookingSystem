using BranchBookingSystem.Data.BaseClasses;

namespace BranchBookingSystem.Data.Models.Responses
{
	public class AddBranchResponse : BaseResponse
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
