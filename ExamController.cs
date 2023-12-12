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

        public ActionResult Add()
        {
            var exam = new Exam();
            return View(exam);
        }

        public ActionResult Success()
        {
            return View();
        }
        public IActionResult Index()
        {
            List<Exam> exams = db.Exam.ToList();
            return View(exams);
        }

        // CREATE: Display the form to create a new exam
        [HttpGet]
        public IActionResult Create()
        {
            Exam exam = new Exam();
            return View(exam);
        }

        // CREATE: Process the form submission to create a new exam
        [HttpPost]
        [ValidateAntiForgeryToken]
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

        // READ: Display details of a specific exam
        public IActionResult Details(int id)
        {
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // UPDATE: Display the form to edit an exam
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // UPDATE: Process the form submission to edit an exam
        [HttpPost]
        [ValidateAntiForgeryToken]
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

        // DELETE: Display the confirmation page to delete an exam
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // DELETE: Process the form submission to delete an exam
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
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