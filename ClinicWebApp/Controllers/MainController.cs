using Microsoft.AspNetCore.Mvc;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
namespace ClinicWebApp.Controllers
{
    public class MainController : Controller
    {
        public IActionResult Index()
        {
            
            ViewBag.message = HttpContext.Session.GetString("username").ToString(); 
            return View();
        }
    }
}
