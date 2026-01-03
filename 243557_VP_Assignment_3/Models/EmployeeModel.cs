using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace _243557_VP_Assignment_3.Models
{
    // This model stores profile details and links them to a Login Account
    public class EmployeeModel
    {
        [Key]
        public int EmployeeId { get; set; }

        

        [Required(ErrorMessage = "Full Name is required")]
        public string Name { get; set; }

        [Required]
        [StringLength(15)] // Standard CNIC format length
        public string CNIC { get; set; } // Note: Requirement says this is Immutable

        [Required]
        [EmailAddress]
        public string Email { get; set; } // Note: Requirement says this is Immutable

        public string Department { get; set; }
        public string Designation { get; set; }

        // I set default to true so new employees can work immediately
        public bool IsActive { get; set; } = true;

        // Foreign Key to the Identity User table (The login account)
        public string IdentityUserId { get; set; }
        [ForeignKey("IdentityUserId")]
        public IdentityUser? IdentityUser { get; set; }
    }
}