using System.ComponentModel.DataAnnotations;

namespace HRMS.DTOs.VacationDto
{
    public class SaveVacationDto
    {
        public long? Id { get; set; }  //Null when creating; has a value when updating.

        [Range(1, long.MaxValue)]
        public long EmployeeId { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }

        [Range(1, long.MaxValue)]
        public long TypeId { get; set; }
        [StringLength(1000)]
        public string? Notes { get; set; }
    }



}
