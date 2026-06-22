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
    public class ServicesController : Controller
    {
        private readonly IUnitOfwork _context;

        public ServicesController(IUnitOfwork context)
        {
            _context = context;
        }

        // GET: Services
        public async Task<IActionResult> Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Services");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            return _context.Services != null ? 
                          View(await _context.Services.GetAllWithIncludes(x=>x.clinic).Where(x=>x.ClinicId==clinicID).ToListAsync()) :
                          Problem("Entity set 'ClinicDBContext.Services'  is null.");
        }

        // GET: Services/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null || _context.Services == null)
            {
                return NotFound();
            }

            var service =  _context.Services.GetById(id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // GET: Services/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Services");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x => x.ClinicId == clinicID), "ClinicId", "ClinicName");

            return View();
        }

        // POST: Services/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceId,ClinicId,ServiceName,ServiceDescription,Amount,Status")] Service service)
        {
            _context.Services.Add(service);
            _context.SaveChangesAsync();
			TempData["success"] = "Service Added Successfully!!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Services/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Services");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            ViewData["ClinicId"] = new SelectList(_context.Clinics.All().Where(x => x.ClinicId == clinicID), "ClinicId", "ClinicName");

            if (id == null || _context.Services == null)
            {
                return NotFound();
            }

            var service =  _context.Services.GetById(id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        // POST: Services/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ServiceId,ClinicId,ServiceName,ServiceDescription,Amount,Status")] Service service)
        {
            if (id != service.ServiceId)
            {
                return NotFound();
            }

            _context.Services.Update(service);
            _context.SaveChangesAsync();
			TempData["success"] = "Service Updated Successfully!!";
            return RedirectToAction(nameof(Index));
           
        }

        // GET: Services/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Services");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Services == null)
            {
                return NotFound();
            }

            var service =  _context.Services
                .GetById( id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Services == null)
            {
                return Problem("Entity set 'ClinicDBContext.Services'  is null.");
            }
            var service =  _context.Services.GetById(id);
            if (service != null)
            {
                //_context.Services.Remove(service);
                service.Status = false;
            }
            
             _context.SaveChangesAsync();
			TempData["success"] = "Service Deleted Successfully!!";

			return RedirectToAction(nameof(Index));
        }

        private bool ServiceExists(int id)
        {
          return (_context.Services?.All().Any(e => e.ServiceId == id)).GetValueOrDefault();
        }
    }
}
