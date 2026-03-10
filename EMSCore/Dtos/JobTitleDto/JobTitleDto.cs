using EMSCore.Dtos.EmployeeJobDtos;
using EMSData.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.JobTitleDto
{
    public class JobTitleDto:BaseJobTitleDto
    {
        public int Id { get; set; }
        public List<EmployeeJobDto> Employees { get; set; }
    }
}
