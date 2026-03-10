using EMSData.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMSData.DataModels
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? FatherName { get; set; }
        public DateTime? Dob { get; set; }
        public Gender Gender { get; set; } = Gender.Male;
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public int RestaurantId { get; set; }
        public int JobId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ArchivedAt { get; set; }

        public virtual Resturant Resturant { get; set; }
        public virtual  JobTitle Job { get; set; }
    }
}
