using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    public class Employee // Class Model == table design in DB
    {
        public long Id { get; set; } // Required

        [MaxLength(50)] // to inside the data base 
        public string FirstName { get; set; }
        [MaxLength(50)]
        public string LastName { get; set; }
        [MaxLength(50)]
        public string? Email { get; set; } // Optinal / Nullable  (?)

        //public string Position { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public decimal? Salary { get; set; }

        [ForeignKey("Department")] // point at Navigations
        public long? DepartmentId { get; set; }
        public Department? Department { get; set; } // Navigation Property 

        [ForeignKey("Manager")]
        public long? ManagerId { get; set; }
        public Employee? Manager { get; set; }

        [ForeignKey("Lookups")]
        public long? PositionId { get; set; }
        public Lookup? Lookups { get; set; }

        [ForeignKey("User")]
        public long? UserId { get; set; }
        public User? User { get; set; }
    }
}
