using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace BranchBookingSystem.Data.BaseClasses
{
	public class SerializableJsonBase
	{
		private string Json { get; set; } = string.Empty;

		protected string ToJson()
		{
			if (String.IsNullOrEmpty(Json))
			{
				Json = JsonConvert.SerializeObject(this, Formatting.Indented);
			}
			return Json;
		}
	}
}
