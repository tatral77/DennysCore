using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSData.DataModels
{
    public class Resturant
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RestaurantName { get; set; }
        public int ResturantCode { get; set; }
        public virtual ICollection<Employee> Employees { get; set; }

    }
}
