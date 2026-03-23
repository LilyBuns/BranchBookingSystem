using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BranchBookingSystem.Worker.Models
{
	public class Workload
	{
		public string Name { get; set; }

		public bool Enabled { get; set; }

		public string CronScheduleExpression { get; set; }

		public string CronScheduleDescription { get; set; }
	}

	public class ScheduleConfig<T> : IScheduleConfig<T>
	{
		public string CronExpression { get; set; }

		public TimeZoneInfo TimeZoneInfo { get; set; }

		public int BatchSize { get; set; }
	}

	public interface IScheduleConfig<T>
	{
		string CronExpression { get; set; }

		TimeZoneInfo TimeZoneInfo { get; set; }

		int BatchSize { get; set; }
	}

}
