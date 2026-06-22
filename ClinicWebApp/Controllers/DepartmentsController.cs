using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NPOI.XSSF.UserModel.Helpers;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;

namespace ClinicWebApp.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly IUnitOfwork _context;

        public DepartmentsController(IUnitOfwork context)
        {
            _context = context;
        }

        // GET: Departments
        public async Task<IActionResult> Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Departments");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            var clinicDBContext = _context.Departments.GetAllWithIncludes(x=>x.Clinic).Where(x=>x.ClinicId==clinicID);
            return View(await clinicDBContext.ToListAsync());
        }

        // GET: Departments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Departments == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .GetAllWithIncludes(x=>x.Clinic)
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // GET: Departments/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Departments");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x=>x.ClinicId==clinicID), "ClinicId", "ClinicName");
            return View();
        }

        // POST: Departments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DepartmentId,DeptName,DeptNum,Status,Notes,ClinicId")] Department department)
        {
           
                 _context.Departments.Add(department);
                 _context.SaveChangesAsync();
                  TempData["success"] = "Department Added Successfully!!";
                return RedirectToAction(nameof(Index));
            
           
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Departments");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Departments == null)
            {
                return NotFound();
            }

            var department =  _context.Departments.GetById(id);
            if (department == null)
            {
                return NotFound();
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x => x.ClinicId == clinicID), "ClinicId", "ClinicName");
            return View(department);
        }

        // POST: Departments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DepartmentId,DeptName,DeptNum,Status,Notes,ClinicId")] Department department)
        {
			_context.Departments.Update(department);
			_context.SaveChangesAsync();
			TempData["success"] = "Department Updated Successfully!!";

			return RedirectToAction(nameof(Index));
           

               }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Departments");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Departments == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .GetAllWithIncludes(x=>x.Clinic)
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Departments == null)
            {
                return Problem("Entity set 'ClinicDBContext.Departments'  is null.");
            }
            var department =  _context.Departments.GetById(id);
            if (department != null)
            {
                //  _context.Departments.Remove(department);
                department.Status = false;

            }
           
			  TempData["success"] = "Department Deleted Successfully!!";

             _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentExists(int id)
        {
          return (_context.Departments?.All().Any(e => e.DepartmentId == id)).GetValueOrDefault();
        }
    }
}
