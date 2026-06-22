using System.Linq.Expressions;
using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }

    }
}
