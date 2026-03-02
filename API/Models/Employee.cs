using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "EmployeeCode is required")]
        [StringLength(100, MinimumLength = 2)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required")]
        public string Position { get; set; } = string.Empty;
  
        [Required(ErrorMessage = "Hire date is required")]
        public DateTime HireDate { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = string.Empty;
         
        public string? PassWord { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";
    }
}
