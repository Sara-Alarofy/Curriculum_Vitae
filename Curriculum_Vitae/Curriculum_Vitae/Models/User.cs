using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Curriculum_Vitae.Models
{
    public class User

    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(90)]
        public string FullName { get; set; }

        [Required]
        [StringLength(110)]
        public string  Email { get; set; }

        [Required]
        [StringLength(100)]
        public string   Phone  { get; set; }

        [Required]
        [StringLength(100)]
        public string PassWork { get; set; }

        [Required]
        [StringLength(100)]
        public string UserRole { get; set; }

    }
}
