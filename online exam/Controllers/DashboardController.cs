using Microsoft.AspNetCore.Mvc;

namespace online_exam.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult Exam()
        {
            return View();
        }
        public IActionResult PreviousExam()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
    }
}
