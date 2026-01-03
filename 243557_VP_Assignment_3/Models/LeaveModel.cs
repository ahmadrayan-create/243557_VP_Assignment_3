using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _243557_VP_Assignment_3.Models
{
    // This model handles the leave request logic and business rules
    public class LeaveModel
    {
        [Key]
        public int LeaveId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public EmployeeModel? Employee { get; set; }

        [Required(ErrorMessage = "Please select leave type")]
        public string LeaveType { get; set; } // Casual / Sick / Annual

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; }

        // Defaulted to Pending per requirements
        public string Status { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}