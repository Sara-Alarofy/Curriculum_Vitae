using Curriculum_Vitae.Models;
using Microsoft.AspNetCore.Mvc;

namespace Curriculum_Vitae.Controllers
{
    public class EmployerController : Controller
    {
        private readonly MyDBContext myDB;
        public EmployerController(MyDBContext myDB)
        {
            this.myDB = myDB;
        }

        public IActionResult postJobPage()
        {
            return View();

        }
        public IActionResult createJobPage()
        {
            return View();

        }
        [HttpPost]
        public IActionResult createJobPage(JOB job)
        {
        
            if (ModelState.IsValid)
            {
                myDB.TBJOB.Add(job);
                myDB.SaveChanges();
                ViewBag.Msg = "تم انشاء وظيفة بنجاح ";
                ModelState.Clear();
                return View();
            }

            return View(job);
        }
    }
}
