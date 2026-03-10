using EMSCore.Dtos.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.EmployeeJobDtos
{
    public class EmployeeJobDto:BaseEmployeeJobDto
    {
        public int Id { get; set; }
        public BaseEmployeeDto Employee { get; set; }
        public BaseJobTitleDto JobTitle { get; set; }
    }
}
