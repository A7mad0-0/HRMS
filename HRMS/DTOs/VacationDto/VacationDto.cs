using HRMS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.DTOs.VacationDto
{
    public class VacationDto
    {
        public long Id { get; set; }
        public string? EmployeeName { get; set; }
        public long? EmployeeId { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public long TypeId { get; set; }
        public string? TypeName { get; set; }

        public string? Notes { get; set; }

    }
}
