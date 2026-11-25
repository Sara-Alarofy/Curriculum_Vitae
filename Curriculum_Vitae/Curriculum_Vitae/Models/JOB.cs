using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Curriculum_Vitae.Models
{
    public class JOB          // كلاس الوظيفة 
    {
        [Key]
        public int JobID { get; set; }

        [Required]
        [StringLength(150)]
        public string jobTitle  { get; set; }

        [Required]
        [StringLength(10)]
        public double Salary { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; }

        [Required]
        [StringLength(50)]
        public string WorkingHouer { get; set; }


    }
}
