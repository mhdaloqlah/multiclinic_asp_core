using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class TreatmentRepository : Repository<Treatment>, ITreatmentRepository
    {
        public TreatmentRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
