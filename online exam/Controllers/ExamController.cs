using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using online_exam.Data;
using online_exam.Models;


namespace Online_Exam.Controllers
{
    public class ExamController : Controller
    {
         OnlineDbContext db = new();

        public ExamController(OnlineDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            List<Exam> exam = db.Exam.ToList();
            return View(exam);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            Exam exam = new ();
            return View(exam);
        }

        [HttpPost]
        public IActionResult Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                db.Add(exam);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(exam);
        }

        public IActionResult Details(int id)
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        [HttpPost]
        public IActionResult Edit(Exam exam)
        {
            if (ModelState.IsValid)
            {
                db.Entry(exam).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(exam);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            db.Exam.Remove(exam);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}