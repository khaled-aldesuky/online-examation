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
        public IActionResult Signup(User user)
        {
            var isEmailExist = db.User.Any(x => x.Email == user.Email);
            if (isEmailExist)
            {
                ModelState.AddModelError("Email", "Email is already exists");
                return View();
            }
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
                return RedirectToAction("UploadPhoto", "UploadPhoto");
            }
            else
            {
                ModelState.TryAddModelError("", "Invalid Email or Password");
            }
            return View(model);
        }
       
       
        public IActionResult Logout()
        {
           //HttpContext.Session.Clear();
            return View();
            //return RedirectToAction("Logout", "Home");
        }
    }
}
