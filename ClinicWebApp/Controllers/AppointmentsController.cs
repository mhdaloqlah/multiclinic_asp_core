using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;

namespace ClinicWebApp.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IUnitOfwork _context;

        public AppointmentsController(IUnitOfwork context)
        {
            _context = context;
        }

        public IActionResult Appointment(int? patientID,string patientName)
        {
            
            ViewBag.patientId = patientID;
            ViewBag.patientName = patientName;
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            var doctors = _context.Users.GetAllWithIncludes(x=>x.Department).Where(x=>x.Department.ClinicId== clinicID);
            ViewBag.doctors = new SelectList(doctors, "UserId", "Firstname");
            return View();
        }

        // GET: ReservationsController
        public IActionResult Index(int id)
        {
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            var appointments = _context.Appointments.GetAllWithIncludes(x => x.User).Where(x => x.User.Department.ClinicId == clinicID).Include(x => x.Patient).Include(x => x.Room).Include(x => x.Service);

            if (id==1)
            {
                    return View(appointments.OrderBy(x=>x.dateTimeFrom));
            }
            else{
                return View(appointments.OrderBy(x => x.dateTimeFrom).Where(x => x.DateAppointment.Date == DateTime.Now.Date));

            }

        }

       

        // GET: ReservationsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ReservationsController/Create
        public ActionResult Create(int patientID, string patientName)
		{
			ViewBag.patientId = patientID;
			ViewBag.patientName = patientName;
            ViewBag.InsuranceNumber = _context.Patients.GetById(patientID).InsuranceNumber;
			int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
			var doctors = _context.Users.GetAllWithIncludes(x => x.Department).Where(x => x.Department.ClinicId == clinicID && x.IsDoctor==true);
			ViewBag.doctors = new SelectList(doctors, "UserId", "FullName");

            ViewBag.service = new SelectList(_context.Services.All().Where(x => x.ClinicId == clinicID), "ServiceId", "ServiceName");

			ViewBag.time = new SelectList(ApplicationStatics.Times());
			ViewBag.timeTo = new SelectList(ApplicationStatics.TimesTo());
            ViewBag.timeMinutes = new SelectList(ApplicationStatics.AppointmentMinutes());
			ViewBag.lstInOutPatient = new SelectList(ApplicationStatics.InOutList());
            ViewBag.lstType = new SelectList(ApplicationStatics.AppointmentType());
            ViewBag.lstStatus = new SelectList(ApplicationStatics.AppointmentStatus());
            ViewBag.lstRooms = new SelectList(_context.Rooms.All().Where(x => x.ClinicID == clinicID), "RoomId","RoomName");
            ViewBag.lstEmergencyType = new SelectList(ApplicationStatics.EmergencyType());

            
			return View();
        }

        // POST: ReservationsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( IFormCollection collection)
        {
			
			try
            {
				int patientID = int.Parse(collection["patientID"].ToString());
				string patientName = collection["patientName"].ToString();
				ViewBag.patientId = patientID;
				ViewBag.patientName = patientName;
				ViewBag.InsuranceNumber = _context.Patients.GetById(patientID).InsuranceNumber;
				int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
				var doctors = _context.Users.GetAllWithIncludes(x => x.Department).Where(x => x.Department.ClinicId == clinicID && x.IsDoctor == true);
				ViewBag.doctors = new SelectList(doctors, "UserId", "FullName");

				ViewBag.service = new SelectList(_context.Services.All().Where(x => x.ClinicId == clinicID), "ServiceId", "ServiceName");

				ViewBag.time = new SelectList(ApplicationStatics.Times());
				ViewBag.timeTo = new SelectList(ApplicationStatics.TimesTo());
				ViewBag.timeMinutes = new SelectList(ApplicationStatics.AppointmentMinutes());
				ViewBag.lstInOutPatient = new SelectList(ApplicationStatics.InOutList());
				ViewBag.lstType = new SelectList(ApplicationStatics.AppointmentType());
				ViewBag.lstStatus = new SelectList(ApplicationStatics.AppointmentStatus());
				ViewBag.lstRooms = new SelectList(_context.Rooms.All().Where(x => x.ClinicID == clinicID), "RoomId", "RoomName");
				ViewBag.lstEmergencyType = new SelectList(ApplicationStatics.EmergencyType());
				if (collection["AppointmentDate"] == "")
                {
                    TempData["error"] = "You have to choose Date for Appointment";
                    return View();
                }
				if (collection["dateTimeFrom"] == "")
				{
                    TempData["error"] = "You have to choose Time for Appointment";
					return View();
				}
				string InOutType = collection["InOut"].ToString();
                int RoomID =Convert.ToInt32( collection["Room"].ToString());
                
                int DoctorID = int.Parse(collection["Doctor"].ToString());
                DateTime dateAppointment =Convert.ToDateTime( collection["AppointmentDate"]);
              //  float timeFrom =float.Parse( collection["TimeFrom"].ToString());
                //float timeTo = float.Parse(collection["TimeTo"].ToString());
                DateTime dateTimeFrom = Convert.ToDateTime(collection["dateTimeFrom"].ToString());
                string type = collection["Type"].ToString();
                string Status = collection["Status"].ToString();
                string EmergencyType = collection["EmergencyType"].ToString();
                int Ellegibilty = int.Parse(collection["Ellegibilty"].ToString());
                string reasonVisting = collection["reasonVisting"].ToString();
                int service = int.Parse(collection["service"].ToString());
                string InsuranceNumber = collection["InsuranceNumber"].ToString();

               
				Appointment appointment = new Appointment();
                appointment.InOut = InOutType;
                appointment.RoomId = RoomID;
                appointment.PatientId = patientID;
                appointment.UserId = DoctorID;
                appointment.dateTimeFrom = dateAppointment + dateTimeFrom.TimeOfDay;
                appointment.dateTimeTo = appointment.dateTimeFrom.AddMinutes(15);
                appointment.AppointmentType = type;
                appointment.Status = Status;
                appointment.EmergencyType = EmergencyType;
                appointment.Ellegibilty = Ellegibilty;
                appointment.ReasonForVisiting = reasonVisting;
                appointment.timeFrom = 0;
                appointment.timeTo = 0;
                appointment.ServiceId = service;
                appointment.PriceMoney = 0;
				
                appointment.ClinicId = clinicID;
                int userID = int.Parse(HttpContext.Session.GetString("userId"));
                appointment.UserWhoReserveId = userID;
                appointment.DateAppointment = dateAppointment;
                appointment.InsuranceNumber = InsuranceNumber;
                appointment.PriceMoney = _context.Services.GetById(service).Amount;
                _context.Appointments.Add(appointment);
                _context.SaveChangesAsync();
                TempData["success"] = "Appiontment Created Successfully";

                return RedirectToAction(nameof(DailyAppointment));
			}
            catch
            {
                return View();
            }
        }

     
        
        public IActionResult DailyAppointment()
        {
            DateTime date = new DateTime();
            date = DateTime.Now.Date;
            
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

           List<Appointment> appointments = _context.Appointments.GetAllWithIncludes(x => x.User)
                .Include(x=>x.Room).Include(x=>x.Patient)
                .OrderBy(x => x.dateTimeFrom).OrderBy(x => x.User.FirstName).OrderBy(x => x.dateTimeFrom)
                .Where(x => x.DateAppointment == date.Date && x.ClinicId == clinicID && x.User.IsDoctor == true).ToList();
            ViewBag.result = appointments;
            List<User> doctors=_context.Users.GetAllWithIncludes(x=>x.Department)
                .Where(x=>x.Department.ClinicId==clinicID && x.IsDoctor==true).ToList();



            ViewBag.doctors = doctors;

            return View(date);
        }

        [HttpPost]
        public IActionResult DailyAppointment(IFormCollection form)
        {

            DateTime date = new DateTime();
            date = DateTime.Now.Date;
            if (form != null)
            {

                date =Convert.ToDateTime( form["dateappointment"]);
            }
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));

            List<Appointment> appointments = _context.Appointments.GetAllWithIncludes(x => x.User).Include(x => x.Room).Include(x => x.Patient).OrderBy
                 (x => x.dateTimeFrom).OrderBy(x => x.User.FirstName).OrderBy(x => x.dateTimeFrom)
                 .Where(x => x.DateAppointment == date.Date && x.ClinicId == clinicID && x.User.IsDoctor == true).ToList();
            ViewBag.result = appointments;
            List<User> doctors = _context.Users.GetAllWithIncludes(x => x.Department)
                .Where(x => x.Department.ClinicId == clinicID && x.IsDoctor == true).ToList();



            ViewBag.doctors = doctors;

            return View(date);
        }

        // GET: ReservationsController/Edit/5
        public ActionResult Edit(int id,int patientId ,string patientname)
        {
            ViewBag.patientId = patientId;
            ViewBag.patientName = patientname;
            ViewBag.appointmentID = id;
            Appointment appointment = _context.Appointments.GetById(id);
            int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
            var doctors = _context.Users.GetAllWithIncludes(x => x.Department).Where(x => x.Department.ClinicId == clinicID && x.IsDoctor == true);
            ViewBag.doctors = new SelectList(doctors, "UserId", "FullName");

            ViewBag.service = new SelectList(_context.Services.All().Where(x => x.ClinicId == clinicID), "ServiceId", "ServiceName");

            ViewBag.time = new SelectList(ApplicationStatics.Times());
            ViewBag.timeTo = new SelectList(ApplicationStatics.TimesTo());
            ViewBag.timeMinutes = new SelectList(ApplicationStatics.AppointmentMinutes());
            ViewBag.lstInOutPatient = new SelectList(ApplicationStatics.InOutList());
            ViewBag.lstType = new SelectList(ApplicationStatics.AppointmentType());
            ViewBag.lstStatus = new SelectList(ApplicationStatics.AppointmentStatus());
            ViewBag.lstRooms = new SelectList(_context.Rooms.All().Where(x => x.ClinicID == clinicID), "RoomId", "RoomName");
            ViewBag.lstEmergencyType = new SelectList(ApplicationStatics.EmergencyType());
            return View(appointment);
        }

        // POST: ReservationsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {

                Appointment appointment = _context.Appointments.GetById(id);

				string InOutType = collection["InOut"].ToString();
				int RoomID = Convert.ToInt32(collection["Room"].ToString());
				int patientID = int.Parse(collection["patientID"].ToString());
				string patientName = collection["patientName"].ToString();
				int DoctorID = int.Parse(collection["Doctor"].ToString());
				DateTime dateAppointment = Convert.ToDateTime(collection["AppointmentDate"]);
				//  float timeFrom =float.Parse( collection["TimeFrom"].ToString());
				//float timeTo = float.Parse(collection["TimeTo"].ToString());
				DateTime dateTimeFrom = Convert.ToDateTime(collection["dateTimeFrom"].ToString());
				string type = collection["Type"].ToString();
				string Status = collection["Status"].ToString();
				string EmergencyType = collection["EmergencyType"].ToString();
				int Ellegibilty = int.Parse(collection["Ellegibilty"].ToString());
				string reasonVisting = collection["reasonVisting"].ToString();
				int service = int.Parse(collection["service"].ToString());
				appointment.InOut = InOutType;
				appointment.RoomId = RoomID;
				appointment.PatientId = patientID;
				appointment.UserId = DoctorID;
				appointment.dateTimeFrom = dateAppointment + dateTimeFrom.TimeOfDay;
				appointment.dateTimeTo = appointment.dateTimeFrom.AddMinutes(15);
				appointment.AppointmentType = type;
				appointment.Status = Status;
				appointment.EmergencyType = EmergencyType;
				appointment.Ellegibilty = Ellegibilty;
				appointment.ReasonForVisiting = reasonVisting;
				appointment.timeFrom = 0;
				appointment.timeTo = 0;
				appointment.ServiceId = service;
				int clinicID = int.Parse(HttpContext.Session.GetString("clinicId"));
				appointment.ClinicId = clinicID;
				int userID = int.Parse(HttpContext.Session.GetString("userId"));
				appointment.UserWhoReserveId = userID;
				appointment.DateAppointment = dateAppointment;

                _context.SaveChangesAsync();
                TempData["success"] = "Appiontment Updated Successfully";

                return RedirectToAction(nameof(DailyAppointment));
            }
            catch
            {
                return View();
            }
        }

        // GET: ReservationsController/Delete/5
        public ActionResult Delete(int id)
        {
            Appointment appointment = _context.Appointments.GetById(id);
            _context.Appointments.Remove(appointment);
            _context.SaveChangesAsync();
            TempData["success"] = "Appiontment Deleted Successfully";

            return RedirectToAction(nameof(DailyAppointment));
        }

       
    }
}
