using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {

        public UserRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }


        public string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes); // .NET 5 +


            }
        }


        public bool loginCheck(string username, string password, out User UserData)
        {
            string passwordAfterMd5 = CreateMD5(password);

            var userData = context.Users.Include(x => x.Department.Clinic).Include(x => x.Designation).FirstOrDefault(
               x => x.Username == username && x.Password == passwordAfterMd5
               );
            if (userData != null)
            {
                UserData = userData;
                return true;
            }
            else
            {
                UserData = null;
                return false;
            }
        }

        public void ResetPassword(int id)
        {
            context.Users.FirstOrDefault(x => x.UserId == id).Password = CreateMD5("clinic@2023");
            context.SaveChanges();
        }
    }
}
