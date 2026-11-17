using System.ComponentModel.DataAnnotations;

namespace HRMS.DTOs.EmployeeDto
{
    public class SaveEmployeeDto
    {
        public long? Id { get; set; }

        [Required]
        [StringLength (50 , MinimumLength = 5)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; } // Optinal / Nullable  (?)

        [Required]
        [Range(1, long.MaxValue)]
        public long? PositionId { get; set; }

        [Required]
        public DateTime? BirthDate { get; set; }
        // ? -> to avoid defalut value if you don't enter
        // [Required] -> to avoid null value if you have only ?
        // ? + [Required] you have to but valid ( BirthDate)


        [Required]
        public string PhoneNumber { get; set; }

        
        public bool IsActive { get; set; } = false;

        [Required]
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
        
        [Range(0 , 9999)]
        public decimal? Salary { get; set; }


        public long? DepartmentId { get; set; }
        public long? ManagerId { get; set; }
        
    }
}
