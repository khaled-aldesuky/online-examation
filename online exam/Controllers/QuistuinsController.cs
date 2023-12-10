using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using online_exam.Data;
using online_exam.Models;

namespace online_exam.Controllers
{
    public class QuistuinsController : Controller
    {
        OnlineDbContext db = new();
        public QuistuinsController(OnlineDbContext context)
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
            return View();

        }
        
        public IActionResult Create()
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
       
        public IActionResult Create(Question qu)
        {

            return RedirectToAction("Index");
        }

    }
}
