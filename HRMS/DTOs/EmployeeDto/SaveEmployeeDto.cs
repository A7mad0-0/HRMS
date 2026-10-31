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
        [StringLength(100, MinimumLength = 5)]
        //public string Position { get; set; }
        public long? PositionId { get; set; }

        [Required]//Data Annotations (Required) To Avoid Null
        public DateTime? BirthDate { get; set; } // we but ? to make the default value = null 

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
