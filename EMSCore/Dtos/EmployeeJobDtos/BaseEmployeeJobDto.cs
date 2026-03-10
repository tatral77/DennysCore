using EMSCore.Dtos.EmployeeDtos;
using EMSData.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.EmployeeJobDtos
{
    public class BaseEmployeeJobDto
    {
        public int EmployeeId { get; set; }
        public int JobTitleId { get; set; }
        public double Rate { get; set; }
        public double OverTimeRate { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ArchivedAt { get; set; }
    }
}
