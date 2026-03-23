using System.Text.Json.Serialization;

namespace BranchBookingSystem.Web.Models
{
	public class AppointmentRequest
	{
		[JsonPropertyName("AppointmentDate")]
		public DateTime AppointmentDate { get; set; }

		[JsonPropertyName("AppointmentTime")]
		public TimeSpan AppointmentTime { get; set; }

		[JsonPropertyName("BranchId")]
		public long BranchId { get; set; }

		[JsonPropertyName("Customer")]
		public Customer Customer { get; set; }
	}
}
