using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class DesignationRepository : Repository<Designation>, IdesignationRepository
    {
        public DesignationRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
