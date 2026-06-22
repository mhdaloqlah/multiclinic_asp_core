using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
