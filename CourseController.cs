using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using online_exam.Data;
using online_exam.Models;

namespace online_exam.Controllers
{
    public class CourseController : Controller
    {

        OnlineDbContext db = new OnlineDbContext();
        public CourseController(OnlineDbContext context)
        {
            db = context;
        }
        public ActionResult Index()
        {
            List<Course> courses;
            courses = db.Course.ToList();
            return View(courses);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create1(Course course)
        {
            db.Course.Add(course);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Create
        public IActionResult Createe()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course newCourse)
        {
            if (ModelState.IsValid)
            {
                db.Course.Add(newCourse);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(newCourse);
        }

        // Read
        public IActionResult Index1()
        {
            var courses = db.Course.ToList();
            return View(courses);
        }

        // Update
        public IActionResult Edit(int id)
        {
            var course = db.Course.Find(id);
            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course updatedCourse)
        {
            if (ModelState.IsValid)
            {
                db.Course.Update(updatedCourse);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(updatedCourse);
        }

        // Delete
        public IActionResult Delete(int id)
        {
            var course = db.Course.Find(id);
            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = db.Course.Find(id);
            db.Course.Remove(course);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
