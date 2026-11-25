using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Curriculum_Vitae.Models
{
    public class JobCondition                 //كلاس  شروط الوظيفة   
    {
        [Key]
        public int ConditionID { get; set; }

        [Required]
        [StringLength(150)]
        public string ConditionValue { get; set; }

        [Required]
        [StringLength(10)]
        public bool isMandatory { get; set; }




        [ForeignKey("co_obj")]                  //   Condition_Type لكلاس  FK 
        public int TypeID { get; set; }
        public Condition_Type co_obj { get; set; }


       
    }
}
