using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSData.DataModels
{
    public class ScheduleWeek
    {
        public int Id { get; set; }
        public int WeekNumber { get; set; }
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
        public int JobScheduleId { get; set; }
        public JobSchedule JobSchedule { get; set; }
    }
}
