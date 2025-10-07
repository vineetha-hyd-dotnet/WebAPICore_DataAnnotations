using DataAnnotations.Validations;
using System.ComponentModel.DataAnnotations;

namespace DataAnnotations.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "ID is required.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")]
        public string Name { get; set; }

        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60.")]
        public int Age { get; set; }

        [CompanyEmailAttribute] //custom validator
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(10000, 200000, ErrorMessage = "Salary must be between 10000 and 200000.")]
        public decimal Salary { get; set; }
    }
}
