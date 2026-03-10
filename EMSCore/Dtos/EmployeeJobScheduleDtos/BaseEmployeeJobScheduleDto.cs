using EMSCore.Dtos.EmployeeJobDtos;
using EMSData.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.EmployeeJobScheduleDtos
{
    public class BaseEmployeeJobScheduleDto
    {
        public int JobScheduleId { get; set; }
        public int EmployeeJobId { get; set; }
        public int StartWeekDayId { get; set; }
        public DayOfWeek StartWeekDay { get; set; }
        public TimeSpan StartTime { get; set; }
        public int EndWeekDayId { get; set; }
        public DayOfWeek EndWeekDay { get; set; }
        public TimeSpan EndTime { get; set; }
        public TimeSpan TotalNormalTime { get; set; }
        public TimeSpan TotalOverTime { get; set; }
        public string TotalTimeinWords { get; set; }
        public string TotalOverTimeinWords { get; set; }
        public double NormalRate { get; set; }
        public double OverTimeRate { get; set; }
        public double TotalNormalAmount { get; set; }
        public double TotalOverTimeAmount { get; set; }
        public bool IsActive { get; set; }
        public BaseEmployeeJobDto EmployeeJob { get; set; }
        public BaseJobScheduleDto JobSchedule { get; set; }
    }
}
