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
        public ActionResult Create(Course course)
        {
            db.Course.Add(course);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
