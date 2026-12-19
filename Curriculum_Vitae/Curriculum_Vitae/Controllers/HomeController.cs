using Curriculum_Vitae.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Curriculum_Vitae.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDBContext myDB; 
        public HomeController(MyDBContext myDB)
        {
            this.myDB = myDB;
        }

        public IActionResult welcomePage()
        {   return View();  
        
        }

        public IActionResult loginPage()
        {
            return View();

        }
        
        
        public IActionResult createAccount()
        {
            return View();
        } 

        [HttpPost]
        public IActionResult loginPage(string Email, string PassWord)
        {
            //داله للتحقق من ان الادخال ليس فارغ 
            if (string.IsNullOrEmpty(Email)|| string.IsNullOrEmpty(PassWord))
            {
                ViewBag.PasswordError = "ادخل البريد الالكتروني و كلمة المرور";
                return View();
            }
            //دالة للمطابقة البيانات المدخلة مع المخزنة 
            var user = myDB.TBUser.FirstOrDefault(u => u.Email == Email && u.PassWord == PassWord);
            if(user == null)
            {
                ViewBag.PasswordError = "البريد الالكتروني او كلمة المرور غير صحيحة";
                return View();
            }

            //دالة شرط للدخول للتحقق من انه باحث او صاحب 
            string input = (Email ?? "").Trim().ToLower();

            // شرط صاحب العمل لتسجيل الدخول 
            if (input.StartsWith("emp") || input == "employer@gimel.com")
            {
                // عدّلي الأكشن والكنترولر حسب الموجود عندك (مثلاً createjob في Employer أو Job)
                return RedirectToAction("createJobPage", "Employer");
            }

            // أي دخول عادي آخر -> يروح لصفحة الباحث / سكيلر
            return RedirectToAction("jobListedPage", "seeker");
        }

        //دالة للتشفير كلمة المرور 
        public string HashPasswordShort(string passWord)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(passWord ?? ""));
            string hex = Convert.ToHexString(bytes);
            return hex.Substring(0, 20);
        }

        [HttpPost]
        public IActionResult createAccount(User user, string confirmPassword)
        {
            if (string.IsNullOrEmpty (confirmPassword) || user.PassWord != confirmPassword)
            {
                ViewBag.ConfirmError = "كلمة المرور غير متطابقة ";
                return View(user);
            }

            if (ModelState.IsValid)
            {
                user.PassWord = HashPasswordShort(user.PassWord);
                myDB.TBUser.Add(user);
                myDB.SaveChanges();
                ViewBag.Msg = "تم انشاء حساب بنجاح ";
                ModelState.Clear();
                return View();
            }

            return View(user);
        }

    }
}
