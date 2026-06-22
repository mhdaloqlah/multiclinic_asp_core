using Clinic.Models;

namespace Clinic.DataAccess.Repository.IRepository
{
    public interface IUserRepository : IRepository<User>
    {
        public bool loginCheck(string username, string password, out User UserData);
        public string CreateMD5(string input);
        public void ResetPassword(int id);
    }
}
