using EMSData.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.JobTitleDto
{
    public class BaseJobTitleDto
    {
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public List<EmployeeJob> Employees { get; set; }
    }
}
