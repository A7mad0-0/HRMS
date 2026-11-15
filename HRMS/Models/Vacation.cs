using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    public class Vacation
    {
        public long Id { get; set; }
        [ForeignKey("Employee")]
        public long? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime CreationDate  { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [ForeignKey("Lookups")]
        public long? TypeId { get; set; }
        public Lookup? Lookups { get; set; } // why we but ? here
        public string? Notes { get; set; }
    }
}
