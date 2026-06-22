using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
namespace ClinicWebApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUnitOfwork _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UsersController(IUnitOfwork context,IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {

            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Users");
            if (!right.View)
            {
               return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            var clinicDBContext = _context.Users.GetAllWithIncludes(u => u.Department).Include(u => u.Designation).Where(x=>x.Department.ClinicId==clinicID);
            return View(await clinicDBContext.ToListAsync());
        }

       

        public IActionResult changePassword(int id)
        {

            int userid = int.Parse(HttpContext.Session.GetString("userId"));
            var user = _context.Users.GetById(userid);
            return View(user);
        }

        [HttpPost]
		public IActionResult changePassword(int id,IFormCollection form)
		{
            int userid = id;
            var user = _context.Users.GetById(userid);
            user.Username = form["Username"].ToString();
            if (user.Username =="")
            {
                ViewBag.message = "You have to type your username";
                return View(user);
            }
            if (form["Password"].ToString()!="" && form["Password2"].ToString() != "" && form["Password"].ToString() == form["Password2"].ToString())
            {
                user.Password =_context.Users.CreateMD5( form["Password"].ToString());
            }
            else
            {
                ViewBag.message = "The Passwords that you type not match";
                return View(user);
            }
            _context.Users.Update(user);
            _context.SaveChangesAsync();
            HttpContext.Session.SetString("username", user.Username);
            ViewBag.message2 = "Your logindata updated successfuly";
            return View(user);
        }
		public IActionResult EditProfile(int id)
        {
            int userid = int.Parse(HttpContext.Session.GetString("userId"));
            var user = _context.Users.GetById(userid);
            @ViewBag.fullname = user.FullName;
            List<string> gender = new List<string>()
            {
                "male","female"
            };

            var c = _context.Countries.All();
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            ViewData["Nationality"] = new SelectList(c, "CountryId", "Edesc");
            ViewData["DepartmentId"] = new SelectList(_context.Departments.All().Where(x => x.ClinicId == clinicID), "DepartmentId", "DeptName");
            ViewData["DesignationId"] = new SelectList(_context.Designations.All().Where(x => x.ClinicId == clinicID), "DesignationId", "DesignationName");
            ViewData["Gender"] = new SelectList(gender);

			return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(int id, [Bind("UserId,DepartmentId,DesignationId,FirstName,MiddleName,LastName,BirthDate,Gender,Nationality,Proof_of_identity,Specialization,CompleteAddress,ContactNumber1,ContactNumber2,Email,Username,Password,Status,Photo,PhotoSignture,IsDoctor,ImageFile, ImageFileSignture")] User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }


            if (user.ImageFile != null)
            {
                string rootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid() + "_" + user.ImageFile.FileName;
                string path = Path.Combine(rootPath + "/images/" + fileName);
                using (var filestream = new FileStream(path, FileMode.Create))
                {
                    user.ImageFile.CopyTo(filestream);
                }
                user.Photo = fileName;
                HttpContext.Session.SetString("photo", user.Photo);
            }
            else
            {
                user.Photo = user.Photo;
            }

            if (user.ImageFileSignture != null)
            {
                string rootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid() + "_" + user.ImageFileSignture.FileName;
                string path = Path.Combine(rootPath + "/images/" + fileName);
                using (var filestream = new FileStream(path, FileMode.Create))
                {
                    user.ImageFileSignture.CopyTo(filestream);
                }
                user.PhotoSignture = fileName;

            }
            else
            {

                user.PhotoSignture = user.PhotoSignture;
            }

            _context.Users.Update(user);
            _context.SaveChangesAsync();
			TempData["success"] = "User Account Updated Successfully";


			return RedirectToAction(nameof(Index));



        }
        public IActionResult logout()
        {
            HttpContext.Session.Remove("username");
            HttpContext.Session.Remove("clinicId");
            HttpContext.Session.Remove("clinicName");
            HttpContext.Session.Remove("completeName");
            HttpContext.Session.Remove("userId");
            HttpContext.Session.Remove("photo");
            HttpContext.Session.Remove("designationID");

            return RedirectToAction("Index","Home");
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .GetAllWithIncludes(u => u.Department)
                .Include(u => u.Designation)
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Users");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            List<string> gender = new List<string>()
            {
                "male","female"
            };
            ViewData["Gender"] = new SelectList(gender);
            
            ViewData["Nationality"] = new SelectList(_context.Countries.All(), "CountryId", "Edesc");
            ViewData["DepartmentId"] = new SelectList(_context.Departments.All().Where(x=>x.ClinicId== clinicID), "DepartmentId", "DeptName");
            ViewData["DesignationId"] = new SelectList(_context.Designations.All().Where(x=>x.ClinicId== clinicID), "DesignationId", "DesignationName");
            return View();
        }



        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,DepartmentId,DesignationId,FirstName,MiddleName,LastName,BirthDate,Gender,Nationality,Proof_of_identity,Specialization,CompleteAddress,ContactNumber1,ContactNumber2,Email,Username,Password,Status,Photo,PhotoSignture,ImageFile,ImageFileSignture,IsDoctor")] User user)
        {
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            List<string> gender = new List<string>()
            {
                "male","female"
            };
            ViewData["Gender"] = new SelectList(gender);

            ViewData["Nationality"] = new SelectList(_context.Countries.All(), "CountryId", "Edesc");
            ViewData["DepartmentId"] = new SelectList(_context.Departments.All().Where(x => x.ClinicId == clinicID), "DepartmentId", "DeptName");
            ViewData["DesignationId"] = new SelectList(_context.Designations.All().Where(x => x.ClinicId == clinicID), "DesignationId", "DesignationName");

            if (_context.Users.All().FirstOrDefault(x => x.Email == user.Email) != null)
                {
                    ViewBag.message = "the email address is Used";

                    return View();
                }

                if (_context.Users.All().FirstOrDefault(x => x.Username == user.Username) != null)
                {
                    ViewBag.message = "the Useranme is Used";
                    return View();
                }

                if (user.ImageFile != null)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid() + "_" + user.ImageFile.FileName;
                    string path = Path.Combine(rootPath + "/images/" + fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        user.ImageFile.CopyTo(filestream);
                    }
                    user.Photo = fileName;

                }
                else
                {
                    user.Photo = "avatar5.png";
                }

                if (user.ImageFileSignture != null)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid() + "_" + user.ImageFileSignture.FileName;
                    string path = Path.Combine(rootPath + "/images/" + fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        user.ImageFileSignture.CopyTo(filestream);
                    }
                    user.PhotoSignture = fileName;

                }
                else
                {
                    user.PhotoSignture = "";
                }

                user.Password = _context.AdminAccounts.CreateMD5(user.Password);
                _context.Users.Add(user);
                _context.SaveChangesAsync();
			TempData["success"] = "User Account Created Successfully";
			return RedirectToAction(nameof(Index));
           


           
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Users");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var user =  _context.Users.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            List<string> gender = new List<string>()
            {
                "male","female"
            };

            var c = _context.Countries.All();
            ViewData["Nationality"] = new SelectList(c, "CountryId", "Edesc");

            ViewData["Gender"] = new SelectList(gender);
            ViewData["DepartmentId"] = new SelectList(_context.Departments.All().Where(x => x.ClinicId == clinicID), "DepartmentId", "DeptName");
            ViewData["DesignationId"] = new SelectList(_context.Designations.All().Where(x => x.ClinicId == clinicID), "DesignationId", "DesignationName");
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,DepartmentId,DesignationId,FirstName,MiddleName,LastName,BirthDate,Gender,Nationality,Proof_of_identity,Specialization,CompleteAddress,ContactNumber1,ContactNumber2,Email,Username,Password,Status,Photo,PhotoSignture,IsDoctor,ImageFile, ImageFileSignture")] User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }

          
                if (user.ImageFile != null)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid() + "_" + user.ImageFile.FileName;
                    string path = Path.Combine(rootPath + "/images/" + fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        user.ImageFile.CopyTo(filestream);
                    }
                    user.Photo = fileName;

                }
                else
                {
                    user.Photo = user.Photo;
                }

                if (user.ImageFileSignture != null)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid() + "_" + user.ImageFileSignture.FileName;
                    string path = Path.Combine(rootPath + "/images/" + fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        user.ImageFileSignture.CopyTo(filestream);
                    }
                    user.PhotoSignture = fileName;

                }
                else
                {

                    user.PhotoSignture = user.PhotoSignture;
                }

                _context.Users.Update(user);
                _context.SaveChangesAsync();
			TempData["success"] = "User Account Updated Successfully";


			return RedirectToAction(nameof(Index));
            

            
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Users");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .GetAllWithIncludes(u => u.Department)
                .Include(u => u.Designation)
                .FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Users == null)
            {
                return Problem("Entity set 'ClinicDBContext.Users'  is null.");
            }
            var user =  _context.Users.GetById(id);
            if (user != null)
            {
                //_context.Users.Remove(user);
                user.Status = false;
            }
            
             _context.SaveChangesAsync();
			TempData["success"] = "User Account Deleted Successfully";

			return RedirectToAction(nameof(Index));
        }


        public IActionResult ResetPassword(int id)
        {
            _context.Users.ResetPassword(id);
            
            TempData["success"] = "User "+ _context.Users.GetById(id).FullName + " Account Password has been reset Successfully";
            return RedirectToAction(nameof(Index));
        }
        private bool UserExists(int id)
        {
          return (_context.Users?.All().Any(e => e.UserId == id)).GetValueOrDefault();
        }
    }
}
