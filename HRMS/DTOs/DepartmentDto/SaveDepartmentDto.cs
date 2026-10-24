using System.ComponentModel.DataAnnotations;

namespace HRMS.DTOs.DepartmentDto
{
    public class SaveDepartmentDto
    {
        public long? Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0, 10)]
        public int? FloorNumber { get; set; }
        public DateTime Age { get; set; }
    }
}
