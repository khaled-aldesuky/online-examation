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
