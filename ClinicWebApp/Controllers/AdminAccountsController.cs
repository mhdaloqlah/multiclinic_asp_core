using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinic.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Clinic.DataAccess.Repository.IRepository;

namespace ClinicWebApp.Controllers
{
    public class AdminAccountsController : Controller
    {
        private readonly IUnitOfwork _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminAccountsController(IUnitOfwork context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: AdminAccounts
        public async Task<IActionResult> Index()
        {
          
            if (HttpContext.Session.GetString("adminId")!=null)
            {
                return _context.AdminAccounts != null ?
                                   View(_context.AdminAccounts.All()) :
                                   Problem("Entity set 'ClinicDBContext.AdminAccounts'  is null.");
            }
            return RedirectToAction("login");
        }



        public IActionResult login()
        {
            return View(); 
        }

        [HttpPost]
        public IActionResult login(IFormCollection form)
        {
            string Username = form["username"].ToString();
            string password = form["password"].ToString();
            AdminAccount user = new AdminAccount();

            // login check code
            bool a = this._context.AdminAccounts.loginCheck(Username, password, out user);
            if (a)
            {
                HttpContext.Session.SetString("username", user.Username);

                HttpContext.Session.SetString("completeName", user.Complete_name);
                HttpContext.Session.SetString("adminId", user.adminId.ToString());
                HttpContext.Session.SetString("photo", user.Photo);
                return RedirectToAction("Index", "AdminAccounts");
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
            var checkEmail = _context.AdminAccounts.All().FirstOrDefault(x => x.Email == emailAddress);
            if (checkEmail != null)
            {
                string NewPassword = "Clinic@2023";


                checkEmail.Password = _context.AdminAccounts.CreateMD5(NewPassword);
                _context.SaveChangesAsync();
                _context.AdminAccounts.SendMail("Reset Password", emailAddress, "Your Password has been reset and your New password is " + NewPassword);
                return RedirectToAction("Index");
            }

            return View();
        }


        // GET: AdminAccounts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null || _context.AdminAccounts == null)
            {
                return NotFound();
            }

            var adminAccount =  _context.AdminAccounts.All().FirstOrDefault(m => m.adminId == id);
            if (adminAccount == null)
            {
                return NotFound();
            }

            return View(adminAccount);
        }

        // GET: AdminAccounts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AdminAccounts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("adminId,Complete_name,Email,Contact,Username,Password,Photo,ImageFile")] AdminAccount adminAccount)
        {
            try
            {
               
                if (adminAccount.ImageFile != null)
                    {
                        string rootPath = _webHostEnvironment.WebRootPath;
                        string fileName = Guid.NewGuid() + "_" + adminAccount.ImageFile.FileName;
                        string path = Path.Combine(rootPath + "/images/" + fileName);
                        using (var filestream = new FileStream(path, FileMode.Create))
                        {
                            adminAccount.ImageFile.CopyToAsync(filestream);
                        }
                        adminAccount.Photo = fileName;

                }
                else
                {
                    adminAccount.Photo = "avatar5.png";
                }
                    adminAccount.Password = _context.AdminAccounts.CreateMD5(adminAccount.Password);
                    _context.AdminAccounts.Add(adminAccount);
                    _context.SaveChangesAsync();
                     TempData["success"] = "Admin Account Added Successfully";
                    return RedirectToAction(nameof(Index));
               

            }
            catch (Exception ex)
            {
                TempData["error"] = "Admin Account not added";

                ViewBag.Message = ex.Message;
                return View();
            }


        }


        public IActionResult logout()
        {
            HttpContext.Session.Remove("username");

            HttpContext.Session.Remove("completeName");
            HttpContext.Session.Remove("adminId");
            HttpContext.Session.Remove("photo");
            return RedirectToAction("login");
        }

        // GET: AdminAccounts/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null || _context.AdminAccounts == null)
            {
                return NotFound();
            }

            var adminAccount = _context.AdminAccounts.GetById(id);
            if (adminAccount == null)
            {
                return NotFound();
            }
            return View(adminAccount);
        }

        // POST: AdminAccounts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("adminId,Complete_name,Email,Contact,Username,Password,Photo,ImageFile")] AdminAccount adminAccount)
        {
            if (id != adminAccount.adminId)
            {
                return NotFound();
            }

           
                try
                {
                    if (adminAccount.ImageFile != null)
                    {
                        string rootPath = _webHostEnvironment.WebRootPath;
                        string fileName = Guid.NewGuid() + "_" + adminAccount.ImageFile.FileName;
                        string path = Path.Combine(rootPath + "/images/" + fileName);
                        using (var filestream = new FileStream(path, FileMode.Create))
                        {
                            adminAccount.ImageFile.CopyToAsync(filestream);
                        }
                        adminAccount.Photo = fileName;

                    }
                    _context.AdminAccounts.Update(adminAccount);
                     _context.SaveChangesAsync();
                TempData["success"] = "Admin Account Updated Successfully";

                return RedirectToAction(nameof(Index));

            }
            catch (DbUpdateConcurrencyException)
                {
                    if (!AdminAccountExists(adminAccount.adminId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
           
           
        }

        // GET: AdminAccounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.AdminAccounts == null)
            {
                return NotFound();
            }

            var adminAccount =  _context.AdminAccounts.All()
                .FirstOrDefault(m => m.adminId == id);
            if (adminAccount == null)
            {
                return NotFound();
            }

            return View(adminAccount);
        }

        // POST: AdminAccounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.AdminAccounts == null)
            {
                return Problem("Entity set 'ClinicDBContext.AdminAccounts'  is null.");
            }
            var adminAccount =  _context.AdminAccounts.GetById(id);
            if (adminAccount != null)
            {
                _context.AdminAccounts.Remove(adminAccount);
                TempData["Message"] = "Admin Account Deleted Successfully";

            }

            _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminAccountExists(int id)
        {
          return (_context.AdminAccounts.All().Any(e => e.adminId == id));
        }
    }
}
