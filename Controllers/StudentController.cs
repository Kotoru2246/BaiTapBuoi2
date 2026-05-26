using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Info()
        {
            // Sử dụng ViewBag cho Name
            ViewBag.Name = "Nguyễn Văn A";

            // Sử dụng ViewData cho Age
            ViewData["Age"] = 20;

            // Sử dụng Model cho Major
            var student = new Student
            {
                Major = "CNTT"
            };

            return View(student);
        }
    }
}
