using Microsoft.AspNetCore.Mvc;
using online_exam.Data;
using online_exam.Models;

namespace online_exam.Controllers
{
    public class RecordingExamController : Controller
    {
        OnlineDbContext db = new();
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Recording()
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            return View(new Exam());
        }
        [HttpPost]
        public IActionResult Recording(Exam Ex)
        {
            
            if (ModelState.IsValid)
            {
                db.Exam.Add(Ex);
                db.SaveChanges();
                return RedirectToAction("Index", "Dashboard");
            }
            return View(Ex);
        }
    }
}
