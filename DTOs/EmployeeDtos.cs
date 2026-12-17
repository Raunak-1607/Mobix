using System.ComponentModel.DataAnnotations;

namespace Mobix.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public string Designation { get; set; } = string.Empty;
    }

    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required(ErrorMessage = "Designation is required")]
        public string Designation { get; set; } = "Sales Employee";
    }

    public class BootstrapManagerDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public int BranchId { get; set; }
    }

    public class UpdateDesignationDto
    {
        [Required(ErrorMessage = "Designation is required")]
        public string Designation { get; set; } = string.Empty;
    }
}
