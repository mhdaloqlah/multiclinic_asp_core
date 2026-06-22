using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinic.Models;
using Clinic.DataAccess.Repository.IRepository;

namespace ClinicWebApp.Controllers
{
    public class CountriesController : Controller
    {
        private readonly IUnitOfwork  unitOfwork;

        public CountriesController(IUnitOfwork unit)
        {
            this.unitOfwork  = unit;
        }

        // GET: Countries
        public async Task<IActionResult> Index()
        {
              return View( unitOfwork.Countries.All());
        }

        // GET: Countries/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null || unitOfwork.Countries == null)
            {
                return NotFound();
            }

            var country =  unitOfwork.Countries
                .GetById(id);
            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        // GET: Countries/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Countries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CountryId,Code,NatCode,Edesc,Adesc,EnatDesc,AnatDesc,Gmt,Isocode,TelecomCode,VoiceFile,Enabled")] Country country)
        {
            if (ModelState.IsValid)
            {
                unitOfwork.Countries.Add(country);
                unitOfwork.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        // GET: Countries/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null || unitOfwork.Countries == null)
            {
                return NotFound();
            }

            var country =  unitOfwork.Countries.GetById(id);
            if (country == null)
            {
                return NotFound();
            }
            return View(country);
        }

        // POST: Countries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CountryId,Code,NatCode,Edesc,Adesc,EnatDesc,AnatDesc,Gmt,Isocode,TelecomCode,VoiceFile,Enabled")] Country country)
        {
            if (id != country.CountryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    unitOfwork.Countries.Update(country);
                     unitOfwork.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CountryExists(country.CountryId))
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
            return View(country);
        }

        // GET: Countries/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null || unitOfwork.Countries == null)
            {
                return NotFound();
            }

            var country =  unitOfwork.Countries
                .GetById( id);
            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        // POST: Countries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (unitOfwork.Countries == null)
            {
                return Problem("Entity set 'ClinicDBContext.Countries'  is null.");
            }
            var country =  unitOfwork.Countries.GetById(id);
            if (country != null)
            {
                unitOfwork.Countries.Delete(id);
            }
            
             unitOfwork.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CountryExists(int id)
        {
          return unitOfwork.Countries.All().Any(e => e.CountryId == id);
        }
    }
}
