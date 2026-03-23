using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BranchBookingSystem.Web.Models
{
	public class Customer
	{
		
		[Required(ErrorMessage = "First name is required")]
		public string FirstName { get; set; }

		[Required(ErrorMessage = "Last nname is required")]
		public string LastName { get; set; }

		[Required(ErrorMessage = "Phone is required")]
		[RegularExpression(@"^0\d{9}$", ErrorMessage = "Phone number must start with 0 and exactly 10 digits.")]
		public string PhoneNumber { get; set; }

		[EmailAddress(ErrorMessage = "Invalid email format")]
		public string? Email { get; set; }
	}
}
