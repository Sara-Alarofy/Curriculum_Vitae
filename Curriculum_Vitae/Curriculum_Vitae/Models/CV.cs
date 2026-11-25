using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Curriculum_Vitae.Models
{
    public class CV
    {
        [Key]
        public int CVID { get; set; }

        [Required]
        [StringLength(2000)]
        public string ProfessionalSummary { get; set; }

        [Required]
        [StringLength(250)]
        public string WorkExperience { get; set; }

        [Required]
        [StringLength(250)]
        public string Education { get; set; }



        [ForeignKey("us_obj")]                  //   User  لكلاس  FK 
        public int UserID { get; set; }
        public User us_obj { get; set; }
    }
}
