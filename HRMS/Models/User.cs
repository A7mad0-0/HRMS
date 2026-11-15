using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    public class User
    {
        //[Required]
        public long Id { get; set; } // i remove long? (check it )

        [MaxLength(100)]
        public string Username { get; set; }
        public string HashedPassword { get; set; }
        public bool IsAdmin { get; set; }
    }
}
