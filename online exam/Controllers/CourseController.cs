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
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            List<Course> courses;
            courses = db.Course.ToList();
            return View(courses);
        }
    
        public ActionResult Create()
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(Course course)
        {
            var name = HttpContext.Session.GetString("Email");
            var password = HttpContext.Session.GetString("Password");

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(password))
            {
                return RedirectToAction("Signin", "Login");
            }
            db.Course.Add(course);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
