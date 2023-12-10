using online_exam.Models;
using Microsoft.AspNetCore.Mvc;
using online_exam.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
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
                if (user.Password == user.RepeatPassword)
                {
                    user.Password = HashPassword(user.Password);
                    user.RepeatPassword = HashPassword(user.RepeatPassword);

                    db.User.Add(user);
                    db.SaveChanges();
                    return RedirectToAction("Signin", "Login");
                }
                else
                {
                    ViewBag.Message = "Password and confirm password do not match.";
                    return View(user);
                }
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
            
            var user = db.User.FirstOrDefault(x => x.Email == model.Email);


            if (user != null && user.Password == HashPassword(model.Password))
            {
                HttpContext.Session.SetString("Email", model.Email);
                HttpContext.Session.SetString("Password", model.Password);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                if (user == null)
                {
                    ModelState.AddModelError("Email", "Invalid Email or Password");
                }
                else
                {
                    ModelState.AddModelError("Password", "Invalid Email or Password");
                }
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return View();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                
                byte[] data = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder stringBuilder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    stringBuilder.Append(data[i].ToString("x2"));
                }

                return stringBuilder.ToString();
            }
        }
    }
}
