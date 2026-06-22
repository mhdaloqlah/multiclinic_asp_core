using Clinic.Models;

namespace Clinic.DataAccess.Repository.IRepository
{
    public interface IAdminAccountRepository : IRepository<AdminAccount>
    {
        public bool loginCheck(string username, string password, out AdminAccount displayName);
        public string CreateMD5(string input);
        public string GetRandomPassword(int length);
        public void SendMail(string subject, string to, string meassage);
    }


}
