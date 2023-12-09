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

        // READ: Display all questions
        public IActionResult Index()
        {
            List<Exam> exam = db.Exam.ToList();
            return View(exam);
        }

        // CREATE: Display the form to create a new question
        [HttpGet]
        public IActionResult Create()
        {
            Exam exam = new ();
            return View(exam);
        }

        // CREATE: Process the form submission to create a new question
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

        // READ: Display details of a specific question
        public IActionResult Details(int id)
        {
            Exam exam = db.Exam.Find(id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // UPDATE: Display the form to edit a question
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

        // UPDATE: Process the form submission to edit a question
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

        // DELETE: Display the confirmation page to delete a question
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

        // DELETE: Process the form submission to delete a question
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