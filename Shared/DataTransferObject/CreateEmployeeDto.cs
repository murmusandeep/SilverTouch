using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObject
{
    public class CreateEmployeeDto
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required]
        public DateTime DateOfJoining { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
