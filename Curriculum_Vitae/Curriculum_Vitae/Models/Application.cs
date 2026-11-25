using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Curriculum_Vitae.Models
{
    public class Application            
    {
        [Key]
        public int JobStatusID { get; set; }

        [Required]
        [StringLength(150)]
        public float MatchScore { get; set; }

        [Required]
        [StringLength(10)]
        public DateOnly DateStatus  { get; set; }

        [Required]
        [StringLength(150)]
        public string Statu { get; set; }


        [ForeignKey("us1_obj")]                  //   User  لكلاس  FK 
        public int UserID { get; set; }
        public User us1_obj { get; set; }


        [ForeignKey("jo_obj")]                  //   JOB  لكلاس  FK 
        public int JobID { get; set; }
        public  JOB jo_obj { get; set; }

    }
}
