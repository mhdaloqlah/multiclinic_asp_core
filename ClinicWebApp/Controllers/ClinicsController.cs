using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinic.Models;
using Microsoft.Data.SqlClient;
using Clinic.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Hosting;

namespace ClinicWebApp.Controllers
{
    public class ClinicsController : Controller
    {
        private readonly IUnitOfwork _context;
        private readonly IWebHostEnvironment _webHostEnvironment;


        public ClinicsController(IUnitOfwork context,IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Clinics
        public async Task<IActionResult> Index()
        {
              return _context.Clinics != null ? 
                          View( _context.Clinics.All()) :
                          Problem("Entity set 'ClinicDBContext.Clinics'  is null.");
        }

        // GET: Clinics/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Clinics == null)
            {
                return NotFound();
            }

            var clinic =  _context.Clinics.All()
                .FirstOrDefault(m => m.ClinicId == id);
            if (clinic == null)
            {
                return NotFound();
            }

            return View(clinic);
        }

        // GET: Clinics/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clinics/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClinicId,ClinicName,OwnerName,ClinicPermit,CompleteAddress,Latitude,Longitude,Email,Phone1,Phone2,Status,ImageFile")] ClinicInfo  clinic)
        {
            try
            {
                if (clinic.ImageFile != null)
                {
                    string rootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid() + "_" + clinic.ImageFile.FileName;
                    string path = Path.Combine(rootPath + "/images/" + fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        clinic.ImageFile.CopyToAsync(filestream);
                    }
                    clinic.ClinicPhoto = fileName;

                }
                else
                {
                    clinic.ClinicPhoto = "clinic.png";
                }

                _context.Clinics.Add(clinic);
                _context.SaveChangesAsync();

                Designation designation = new Designation();
                designation.DesignationName = "Clinic Admin";
                designation.Status = true;
                designation.ClinicId = clinic.ClinicId;
                _context.Designations.Add(designation);
                _context.SaveChangesAsync();
				_context.Rights.addAdminRights(designation.ClinicId, designation.DesignationId);



				Department department = new Department();
                department.DeptName = "IT";
                department.ClinicId = clinic.ClinicId;
                department.Notes = "";
                department.DeptNum = "001";
                department.Status = true;
                _context.Departments.Add(department);
                _context.SaveChangesAsync();
                User user = new User() {
                    FirstName = clinic.OwnerName,
                    LastName = clinic.OwnerName,
                    BirthDate = DateTime.Now,
                    CompleteAddress = clinic.CompleteAddress,
                    ContactNumber1 = clinic.Phone1,
                    ContactNumber2 = clinic.Phone2,
                    Username = clinic.ClinicName+ "_admin",
                    Password = _context.AdminAccounts.CreateMD5("admin"),
                    DepartmentId = department.DepartmentId,
                    DesignationId = designation.DesignationId,
                    Email = clinic.Email,
                    Photo = "avatar5.png",
                    Status = true,
                    Nationality = "Syria",
                    Gender = "Male",
                    Proof_of_identity = "",
                    Specialization = "",
                    
                };
                _context.Users.Add(user);
                _context.SaveChangesAsync();
                TempData["success"] = "Clinic Added Successfully";

                string EmailMessage = "Your Username Account is = " +user.Email+"<br> your passowrd is = "+ user.Password ;
              //  _context.AdminAccounts.SendMail("Account Login Info", user.Email, EmailMessage);
                return RedirectToAction(nameof(Index));
            }
            catch 
            {
                return View(clinic);

            }
           
        }

        // GET: Clinics/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null || _context.Clinics == null)
            {
                return NotFound();
            }

            var clinic =  _context.Clinics.GetById(id);
            if (clinic == null)
            {
                return NotFound();
            }
            return View(clinic);
        }

        // POST: Clinics/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClinicId,ClinicName,OwnerName,ClinicPermit,CompleteAddress,Latitude,Longitude,Email,Phone1,Phone2,Status,ClinicPhoto,ImageFile")] ClinicInfo clinic)
        {
            if (id != clinic.ClinicId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (clinic.ImageFile != null)
                    {
                        string rootPath = _webHostEnvironment.WebRootPath;
                        string fileName = Guid.NewGuid() + "_" + clinic.ImageFile.FileName;
                        string path = Path.Combine(rootPath + "/images/" + fileName);
                        using (var filestream = new FileStream(path, FileMode.Create))
                        {
                            clinic.ImageFile.CopyToAsync(filestream);
                        }
                        clinic.ClinicPhoto = fileName;

                    }

                    _context.Clinics.Update(clinic);
                     _context.SaveChangesAsync();
                    TempData["success"] = "Clinic Updated Successfully";

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClinicExists(clinic.ClinicId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(clinic);
        }

        // GET: Clinics/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Clinics == null)
            {
                return NotFound();
            }

            var clinic =  _context.Clinics.All()
                .FirstOrDefault(m => m.ClinicId == id);
            if (clinic == null)
            {
                return NotFound();
            }

            return View(clinic);
        }

        // POST: Clinics/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Clinics == null)
            {
                return Problem("Entity set 'ClinicDBContext.Clinics'  is null.");
            }
            var clinic =  _context.Clinics.GetById(id);
            if (clinic != null)
            {
                // _context.Clinics.Remove(clinic);

                clinic.Status = false;
            }
            
             _context.SaveChangesAsync();
            TempData["success"] = "Clinic Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }

        private bool ClinicExists(int id)
        {
          return (_context.Clinics?.All().Any(e => e.ClinicId == id)).GetValueOrDefault();
        }
    }
}
