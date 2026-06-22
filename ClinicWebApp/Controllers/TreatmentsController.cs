using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicWebApp.Controllers
{
    public class TreatmentsController : Controller
    {
        private readonly IUnitOfwork _context;

        public TreatmentsController(IUnitOfwork context)
        {
            _context = context;
        }


        // GET: TreatmentController
        public ActionResult Index()
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Treatments");
            if (!right.View)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            var treatments = _context.Treatments.
                GetAllWithIncludes(x=>x.Appointment.User)
                .OrderByDescending(x => x.Appointment.dateTimeFrom).ToList(); ;
            ViewBag.treatments = treatments;
            return View();
        }

        public ActionResult DoctorTreatment()
        {
            int doctorId = int.Parse( HttpContext.Session.GetString("userId"));
            var treatments = _context.Treatments.
                GetAllWithIncludes(x => x.Appointment.Patient)
                .Where(x=>x.Appointment.UserId==doctorId).
                OrderByDescending(x=>x.Appointment.dateTimeFrom).ToList();
            ViewBag.treatments = treatments;
            return View();
        }

        public ActionResult PatientTreatment(int id, string fullname)
        {
            var treatments = _context.Treatments.
                GetAllWithIncludes(x => x.Appointment.User)
                .Where(x => x.patientId == id).
                OrderByDescending(x => x.Appointment.dateTimeFrom).ToList();
            ViewBag.treatments = treatments;
            ViewBag.fullname = fullname;
            return View();
        }


        public JsonResult GetFirstTreatment()
        {
            var treament = _context.Treatments.All().FirstOrDefault();
            return new JsonResult(Ok(treament));
        }
        public IActionResult TreatmentReport(int id)
        {
            var treatment = _context.Treatments.
                 GetAllWithIncludes(x => x.Appointment.Patient)
                 .Include(x=>x.Appointment.User)
                 .Where(x => x.TreatmentId ==id)
                 .FirstOrDefault();
            ViewBag.ClinicName = HttpContext.Session.GetString("clinicName");
            ViewBag.doctorname = HttpContext.Session.GetString("completeName");

            int clinicid =int.Parse( HttpContext.Session.GetString("clinicId"));
            ViewBag.clinicImg = _context.Clinics.GetById(clinicid).ClinicPhoto;
            return View(treatment);
        }

        // GET: TreatmentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TreatmentController/Create
        public ActionResult Create(int id, int patientId)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Treatments");
            if (!right.Add)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }

            var patient = _context.Patients.GetById(patientId);
            ViewBag.patientID = patientId;
            ViewBag.patientName = patient.FullName;
            ViewBag.appointmentID = id;
            ViewBag.treatmentDate = _context.Appointments.GetById(id).dateTimeFrom.ToShortDateString();
            ViewBag.treatrmentTime = _context.Appointments.GetById(id).dateTimeFrom.ToShortTimeString();
            return View();
        }

        // POST: TreatmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                int appointmentId =Convert.ToInt32( collection["appointmentId"]);
                int patientId = Convert.ToInt32(collection["patientId"]);
                string desc = collection["desc"].ToString();
                string treatment = collection["treatment"].ToString();

                Treatment NewTreatment = new Treatment()
                {
                    AppointmentId = appointmentId,
                    TreatmentDesc= desc,
                    TreetmentText= treatment,
                    patientId = patientId
                };
                _context.Treatments.Add(NewTreatment);
                _context.SaveChangesAsync();
                TempData["success"] = "Treatment Added Scuccessfully";
                return RedirectToAction("DailyAppointment", "Appointments");
            }
            catch
            {
                return View();
            }
        }

        // GET: TreatmentController/Edit/5
        public ActionResult Edit(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Treatments");
            if (!right.Edit)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            Treatment treatment = _context.Treatments.GetAllWithIncludes(x=>x.Appointment.Patient)
                .Where(x=>x.TreatmentId==id).FirstOrDefault();
           
            return View(treatment);
        }

        // POST: TreatmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {

                Treatment treatment = _context.Treatments.GetById(id);
                treatment.TreatmentDesc = collection["TreatmentDesc"].ToString();
                treatment.TreetmentText = collection["TreetmentText"].ToString();
                _context.SaveChangesAsync();
                TempData["success"] = "Treatment Updated Scuccessfully";

                return RedirectToAction(nameof(Edit));
            }
            catch
            {
                return View();
            }
        }

        // GET: TreatmentController/Delete/5
        public ActionResult Delete(int id)
        {
            int designationID = int.Parse(HttpContext.Session.GetString("designationID"));
            var right = _context.Rights.All().
                FirstOrDefault(x => x.DesignationId == designationID && x.Screen == "Treatments");
            if (!right.Delete)
            {
                return RedirectToAction("ErrorRightsMessage", "Home");
            }
            var treatment = _context.Treatments.GetById(id);
            _context.Treatments.Remove(treatment);
            _context.SaveChangesAsync();
            TempData["success"] = "Treatment Deleted Scuccessfully";

            return RedirectToAction(nameof(DoctorTreatment));
        }

        
    }
}
