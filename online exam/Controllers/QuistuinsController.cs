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

            return View();
        }
        
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
       
        public IActionResult Create(Question qu)
        {

            return RedirectToAction("Index");
        }

    }
}
