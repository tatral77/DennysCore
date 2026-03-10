using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSData.DataModels
{
    public class JobSchedule
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Description { get; set; }
        public int SchedualYear { get; set; }
        public double ForcastedSale { get; set; }
        public double Percentage { get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime CreatedOn { get; set; }=DateTime.Now;
        public int RestaurantId { get; set; }
        public Resturant Resturant { get; set; }
    }
}
