using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
namespace ClinicWebApp.Controllers
{
    public class DesignationsController : Controller
    {
        private readonly IUnitOfwork _context;

        public DesignationsController(IUnitOfwork context)
        {
            _context = context;
        }

        // GET: Designations
        public async Task<IActionResult> Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Designations");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

          
            return _context.Designations != null ? 
                          View( _context.Designations.GetAllWithIncludes(x=>x.Clinic).Where(x=>x.ClinicId==clinicID)) :
                          Problem("Entity set 'ClinicDBContext.Designations'  is null.");
        }

        // GET: Designations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Designations == null)
            {
                return NotFound();
            }

            var designation =  _context.Designations.All()
                .FirstOrDefault(m => m.DesignationId == id);
            if (designation == null)
            {
                return NotFound();
            }

            return View(designation);
        }

        // GET: Designations/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Designations");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x => x.ClinicId == clinicID), "ClinicId", "ClinicName");

            return View();
        }

        // POST: Designations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DesignationId,DesignationName,Status,ClinicId")] Designation designation)
        {
            
            _context.Designations.Add(designation);
            _context.SaveChangesAsync();
			int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            _context.Rights.addRights(clinicID, designation.DesignationId);
            TempData["success"] = "Designation Added Successfully!!";

            return RedirectToAction(nameof(Index));
            
        }



        // GET: Designations/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Designations");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x => x.ClinicId == clinicID), "ClinicId", "ClinicName");

            if (id == null || _context.Designations == null)
            {
                return NotFound();
            }

            var designation =  _context.Designations.GetById(id);
            if (designation == null)
            {
                return NotFound();
            }
            return View(designation);
        }

        // POST: Designations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DesignationId,DesignationName,Status,ClinicId")] Designation designation)
        {
            if (id != designation.DesignationId)
            {
                return NotFound();
            }

           
                    _context.Designations.Update(designation);
                     _context.SaveChangesAsync();
                    TempData["success"] = "Designation Updates Successfully!!";

                
                return RedirectToAction(nameof(Index));
         
        }

        // GET: Designations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Designations");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Designations == null)
            {
                return NotFound();
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            var designation = _context.Designations.All().Where(x => x.ClinicId == clinicID)
                .FirstOrDefault(m => m.DesignationId == id);
            if (designation == null)
            {
                return NotFound();
            }

            return View(designation);
        }

        // POST: Designations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Designations == null)
            {
                return Problem("Entity set 'ClinicDBContext.Designations'  is null.");
            }
            var designation =  _context.Designations.GetById(id);
            if (designation != null)
            {
                //_context.Designations.Remove(designation);
                designation.Status = false;
            }
            
             _context.SaveChangesAsync();
            TempData["success"] = "Designation Deleted Successfully!!";

            return RedirectToAction(nameof(Index));
        }

        private bool DesignationExists(int id)
        {
          return (_context.Designations?.All().Any(e => e.DesignationId == id)).GetValueOrDefault();
        }
    }
}
