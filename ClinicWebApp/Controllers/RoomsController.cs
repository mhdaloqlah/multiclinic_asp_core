using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicWebApp;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;

namespace ClinicWebApp.Controllers
{
    public class RoomsController : Controller
    {
        private readonly IUnitOfwork _context;

        public RoomsController(IUnitOfwork context)
        {
            _context = context;
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Rooms");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            var clinicDBContext = _context.Rooms.GetAllWithIncludes(r => r.Clinic).Where(x=>x.ClinicID==clinicID);
            return View(await clinicDBContext.ToListAsync());
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Rooms == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .GetAllWithIncludes(r => r.Clinic)
                .FirstOrDefaultAsync(m => m.RoomId == id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: Rooms/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Rooms");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicID"] = new SelectList(_context.Clinics.All().Where(x=>x.ClinicId==clinicID), "ClinicId", "ClinicId");
            return View();
        }

        // POST: Rooms/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoomId,RoomName,ClinicID")] Room room)
        {
            
                _context.Rooms.Add(room);
                _context.SaveChangesAsync();
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicID"] = new SelectList(_context.Clinics.All().Where(x=>x.ClinicId==clinicID), "ClinicId", "ClinicId", room.ClinicID);
            TempData["success"] = "Room Added Successfully!!";

            return RedirectToAction(nameof(Index));
  }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Rooms");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Rooms == null)
            {
                return NotFound();
            }

            var room =  _context.Rooms.GetById(id);
            if (room == null)
            {
                return NotFound();
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            ViewData["ClinicID"] = new SelectList(_context.Clinics.All().Where(x=>x.ClinicId==clinicID), "ClinicId", "ClinicId", room.ClinicID);
            return View(room);
        }

        // POST: Rooms/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoomId,RoomName,ClinicID")] Room room)
        {
            if (id != room.RoomId)
            {
                return NotFound();
            }

            
                    _context.Rooms.Update(room);
                    _context.SaveChangesAsync();
                
                TempData["success"] = "Room Updated Successfully!!";

                return RedirectToAction(nameof(Index));
            
         
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Rooms");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Rooms == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .GetAllWithIncludes(r => r.Clinic)
                .FirstOrDefaultAsync(m => m.RoomId == id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Rooms == null)
            {
                return Problem("Entity set 'ClinicDBContext.Rooms'  is null.");
            }
            var room =  _context.Rooms.GetById(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
            }
            TempData["success"] = "Room Deleted Successfully!!";

            _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RoomExists(int id)
        {
          return (_context.Rooms?.All().Any(e => e.RoomId == id)).GetValueOrDefault();
        }
    }
}
