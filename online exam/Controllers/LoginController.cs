using online_exam.Models;
using Microsoft.AspNetCore.Mvc;
using online_exam.Data;
using Microsoft.EntityFrameworkCore;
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
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
                string hashedRepeatPassword = BCrypt.Net.BCrypt.HashPassword(user.RepeatPassword);
                user.Password = hashedPassword;
                user.RepeatPassword = hashedRepeatPassword;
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
            var decrypt = model.Password;
            var User = db.User.Where(x => x.Email == model.Email && x.Password == model.Password).FirstOrDefault();

            bool PasswordMatch = BCrypt.Net.BCrypt.Verify(decrypt, model.Password);

            if (User != null && PasswordMatch)
            {
                HttpContext.Session.SetInt32("ID", model.UserId);
                return RedirectToAction("Dashboard", "Dashboard");
            }
            else
            {
                ModelState.TryAddModelError("", "Invalid Email or Password");
            }
            return View(model);
        }

        public IActionResult Welcome()
        {
            ViewBag.Message = "Success Login";
            ViewBag.Message2 = HttpContext.Session.GetString("UserName");

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View();
        }
    }
}
