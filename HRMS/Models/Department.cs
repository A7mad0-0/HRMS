using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    public class Department
    {
        public long Id { get; set; }
        [MaxLength(50)]
        public required string Name { get; set; }
        public string? Description {  get; set; }
        public int FloorNumber {  get; set; }
       
    }
}
