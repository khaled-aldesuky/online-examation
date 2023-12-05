using online_exam.Models;
using Microsoft.AspNetCore.Mvc;
using online_exam.Data;

namespace online_exam.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        OnlineDbContext db = new OnlineDbContext();
        public LoginController (OnlineDbContext context)
        {
            db = context;
        }
        public IActionResult Signup()
        {
            return View(new User());
        }
        [HttpPost]
        public ActionResult Signup(User user)
        {

            if (ModelState.IsValid)
            {
                db.User.Add(user);
                db.SaveChanges();
                return RedirectToAction("Signin", "Login");
            }
            return View(user);

        }
        public IActionResult Signin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signin(User model)
        {
            var User = db.User.FirstOrDefault(x => x.Email == model.Email);
            if (User != null && User.Password == model.Password )
            {
                HttpContext.Session.SetInt32("ID", User.UserId);
                return RedirectToAction("index", "Home");
            }
            else
            {
                ModelState.TryAddModelError("", "Invalid Email or Password");
            }
            return View(model);
        }
       
       

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("index", "Home");
        }
    }
}
