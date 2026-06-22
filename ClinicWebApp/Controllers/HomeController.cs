using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
namespace ClinicWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly  IUnitOfwork _unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfwork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult ErrorRightsMessage()
        {
            return View();
        }
       
        [HttpPost]
        public  IActionResult Index(IFormCollection form)
        {
            string Username = form["username"].ToString();
            string password = form["password"].ToString();
            User user = new User();

            // login check code
            bool a = this._unitOfWork.Users.loginCheck(Username, password, out user);
            if (a)
            {
                
                HttpContext.Session.SetString("username", user.Username);

                HttpContext.Session.SetString("completeName", user.FullName);
                HttpContext.Session.SetString("userId", user.UserId.ToString());
                HttpContext.Session.SetString("photo", user.Photo);
                HttpContext.Session.SetString("clinicId", user.Department.ClinicId.ToString());
                string clinicName = user.Department.Clinic.ClinicName;
                HttpContext.Session.SetString("clinicName", clinicName);
                HttpContext.Session.SetString("designationID", user.DesignationId.ToString());

                return RedirectToAction("Index", "Users");
            }
            else
            {
                ViewBag.message = "Wrong username Or Password";
                return View();
            }


        }

        
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(IFormCollection form)
        {
            string emailAddress = form["email"];
            var checkEmail = _unitOfWork.Users.All().FirstOrDefault(x=>x.Email==emailAddress);
            if (checkEmail!=null)
            {
                string NewPassword = "Clinic@2023";


                checkEmail.Password = _unitOfWork.Users.CreateMD5(NewPassword);
                _unitOfWork.SaveChangesAsync();
                _unitOfWork.AdminAccounts.SendMail("Reset Password", emailAddress,"Your Password has been reset and your New password is "+NewPassword);
                return RedirectToAction("Index");
            }
           
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}