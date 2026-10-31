using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    // famous in interprice companies 
    public class Lookup
    {
        public long Id { get; set; }
        public int MajorCode { get; set; } // Ma
        public int MinorCode { get; set; } // Mj

        [MaxLength(50)]
        public string Name { get; set; }
    }
}
