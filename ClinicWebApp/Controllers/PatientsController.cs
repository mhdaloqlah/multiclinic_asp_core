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
    public class PatientsController : Controller
    {
        private readonly IUnitOfwork  _context;

        public PatientsController(IUnitOfwork context)
        {
            _context = context;
        }




        // GET: Patients
        public  IActionResult Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Patients");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            return _context.Patients != null ? 
                          View( _context.Patients.All()) :
                          Problem("Entity set 'ClinicDBContext.Patients'  is null.");
        }


        public IActionResult search()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Patients");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            return View();
        }

        [HttpGet]
        public IActionResult search(string search)
        {

            
            string name = search;
            if (search ==null)
            {
                name = "";
            }
            ViewBag.patients = _context.Patients.All().Where(
                x=>x.FullName.Contains(name)
                );
            return View();
        }


        // GET: Patients/Details/5
        public async Task<IActionResult> Details(int? id, string name)
        {
            if (id == null || _context.Patients == null)
            {
                return NotFound();
            }

            var patient =  _context.Patients.All()
                .FirstOrDefault(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Patients");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            List<string> lst = new List<string>();
            lst.Add("male");
            lst.Add("female");
            ViewData["Gender"] = new SelectList(lst);
            var c = _context.Countries.All();
            ViewData["Nationality"] = new SelectList(c,"CountryId","Edesc");
            return View();
        }

        // POST: Patients/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,FirstName,MiddleName,LastEname,BirthDate,Gender,Nationality,Proof_of_identity,CompleteAddress,ContactNumber1,ContactNumber2,Email,InsuranceNumber,InsuranceCompany,Status")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Add(patient);
                 _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
			List<string> lst = new List<string>();
			lst.Add("male");
			lst.Add("female");
			ViewData["Gender"] = new SelectList(lst);
			var c = _context.Countries.All();
			ViewData["Nationality"] = new SelectList(c, "CountryId", "Edesc");
			return View(patient);
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Patients");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            List<string> lst = new List<string>();
            lst.Add("male");
            lst.Add("female");
            ViewData["Gender"] = new SelectList(lst);
            var c = _context.Countries.All();
            ViewData["Nationality"] = new SelectList(c, "CountryId", "Edesc");

            if (id == null || _context.Patients == null)
            {
                return NotFound();
            }

            var patient =  _context.Patients.GetById(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patients/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientId,FirstName,MiddleName,LastEname,BirthDate,Gender,Nationality,Proof_of_identity,CompleteAddress,ContactNumber1,ContactNumber2,Email,InsuranceNumber,InsuranceCompany,Status")] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Patients.Update(patient);
                    _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patient.PatientId))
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
			List<string> lst = new List<string>();
			lst.Add("male");
			lst.Add("female");
			ViewData["Gender"] = new SelectList(lst);
			var c = _context.Countries.All();
			ViewData["Nationality"] = new SelectList(c, "CountryId", "Edesc");
			return View(patient);
        }

        // GET: Patients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Patients");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            if (id == null || _context.Patients == null)
            {
                return NotFound();
            }

            var patient =  _context.Patients.All()
                .FirstOrDefault(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Patients == null)
            {
                return Problem("Entity set 'ClinicDBContext.Patients'  is null.");
            }
            var patient =  _context.Patients.GetById(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
            }
            
             _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
          return (_context.Patients?.All().Any(e => e.PatientId == id)).GetValueOrDefault();
        }
    }
}
