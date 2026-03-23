namespace BranchBookingSystem.Data.Models.Responses
{
	public  class UpdateBranchStatusResponse
	{
		public long BranchId { get; set; }
		public bool Active { get; set; }
		public DateTime? UpdateDate { get; set; }
	}
}
