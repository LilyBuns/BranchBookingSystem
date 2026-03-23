
namespace BranchBookingSystem.Data.Models
{
	public class Branch
	{
		public long BranchId { get; set; }
		public string Name { get; set; }
		public string Address { get; set; }
		public string? City { get; set; }
		public string? PostalCode { get; set; }
		public string? Phone { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? UpdateDate { get; set; } = null;
		public bool Active { get; set; }
	}
}
