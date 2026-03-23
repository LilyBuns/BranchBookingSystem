namespace BranchBookingSystem.Web.Models
{
	public class Branch
	{
		public long BranchId { get; set; }

		public string Name { get; set; }

		public string Address { get; set; }

		public string City { get; set; }

		public string? Postalcode { get; set; }

		public string Phone { get; set; }
	}
}
