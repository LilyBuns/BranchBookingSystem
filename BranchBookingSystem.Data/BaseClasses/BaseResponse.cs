using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BranchBookingSystem.Data.BaseClasses
{
	public class BaseResponse : SerializableJsonBase
	{
		public int Code { get; set; }
		public string Response { get; set; } = string.Empty;
		
	}
}
