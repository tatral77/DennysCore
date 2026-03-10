using EMSData.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSCore.Dtos.EmployeeDtos
{
    public class EmployeeDto:BaseEmployeeDto
    {
        public int Id { get; set; }
        public virtual ResturantDto Resturant { get; set; }
        public virtual JobTitleDto Job { get; set; }
    }
}
