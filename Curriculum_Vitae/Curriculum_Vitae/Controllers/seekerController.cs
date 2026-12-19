using Microsoft.AspNetCore.Mvc;

namespace Curriculum_Vitae.Controllers
{
    public class seekerController: Controller
    {
        public IActionResult jobListedPage()
        {
            return View();

        }
        public IActionResult applicationStatusPage()
        {
            return View();

        }
        
    }
}
