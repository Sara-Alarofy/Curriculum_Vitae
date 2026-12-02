using Curriculum_Vitae.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Curriculum_Vitae.Controllers
{
    public class HomeController : Controller
    {
      public IActionResult welcomePage()
        {   return View();  
        
        }

        public IActionResult loginPagePage()
        {
            return View();

        }

        public IActionResult jobListedPage()
        {
            return View();

        }

        public IActionResult postJobPage()
        {
            return View();

        }


    }
}
