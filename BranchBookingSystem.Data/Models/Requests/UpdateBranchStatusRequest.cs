namespace BranchBookingSystem.Data.Models.Requests
{
	public class UpdateBranchStatusRequest
	{
		public long BranchId { get; set; }
		public bool Active { get; set; }
	}
}
