using System.ComponentModel.DataAnnotations;

namespace Curriculum_Vitae.Models
{
    public class Condition_Type       // كلاس نوع الشروط 
    {
        [Key]
        public int TypeID { get; set; }

        [Required]
        [StringLength(150)]
        public string title { get; set; }
    }
}
