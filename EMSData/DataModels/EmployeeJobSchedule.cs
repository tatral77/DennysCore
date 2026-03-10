using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSData.DataModels
{
    public class EmployeeJobSchedule
    {
        public int Id { get; set; }
        public int JobScheduleId { get; set; }
        public int EmployeeJobId { get; set; }
        public int StartWeekDayId { get; set; }
        public TimeSpan StartTime { get; set; }
        public int EndWeekDayId { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsActive { get; set; }
        public EmployeeJob EmployeeJob { get; set; }
        public JobSchedule JobSchedule { get; set; }
    }
}
