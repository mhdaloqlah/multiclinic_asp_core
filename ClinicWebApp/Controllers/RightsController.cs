using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Construction;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace ClinicWebApp.Controllers
{
	public class RightsController : Controller
	{
		private readonly IUnitOfwork _context;

		public RightsController(IUnitOfwork clinicDBContext)
		{
			this._context = clinicDBContext;
		}

		public IActionResult Index(int designationId)
		{

            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            var rights = _context.Rights.GetAllWithIncludes(x=>x.Designation)
				.Where(x=>x.Designation.ClinicId== clinicID && x.DesignationId== designationId);

            var model = _context.Rights.GetRights(designationId);
			ViewBag.dedinationName = _context.Designations.GetById(designationId).DesignationName;
            return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult RightsSelection(List<CheckboxRights> rights)
		{
            _context.Rights.changeRight(rights);
			TempData["success"] = "Rights Saved Successfully!!";

			return RedirectToAction(nameof(Index),"Designations");
		}

	

    }
}
