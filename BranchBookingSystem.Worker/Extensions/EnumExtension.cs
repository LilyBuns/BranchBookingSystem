namespace BranchBookingSystem.Worker.Extensions
{
	public static class EnumExtension
	{
		public static string Description(this Enum value)
		{
			object[] customAttributes = value.GetType().GetField(value.ToString()).GetCustomAttributes(inherit: false);
			object? obj = null;

			if (customAttributes.Any())
			{
				obj = customAttributes[0];
			}

			return ((dynamic)obj)?.Description ?? "Description not found";
		}
	}
}
