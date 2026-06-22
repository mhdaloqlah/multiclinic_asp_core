using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class ClinicRepository : Repository<ClinicInfo>, IClinicRepository
    {
        public ClinicRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
