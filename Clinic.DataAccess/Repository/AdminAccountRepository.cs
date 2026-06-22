using Clinic.Models;
using MailKit.Net.Smtp;
using MimeKit;

using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Clinic.DataAccess.Repository.IRepository;

namespace Clinic.DataAccess.Repository
{
    public class AdminAccountRepository : Repository<AdminAccount>, IAdminAccountRepository
    {
        public AdminAccountRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }

        public bool loginCheck(string username, string password, out AdminAccount displayName)
        {
            string passwordAfterMd5 = CreateMD5(password);

            var userData = context.AdminAccounts.FirstOrDefault(
               x => x.Username == username && x.Password == passwordAfterMd5
               );
            if (userData != null)
            {
                displayName = userData;
                return true;
            }
            else
            {
                displayName = null;
                return false;
            }
        }

        public string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes); // .NET 5 +

                // Convert the byte array to hexadecimal string prior to .NET 5
                // StringBuilder sb = new System.Text.StringBuilder();
                // for (int i = 0; i < hashBytes.Length; i++)
                // {
                //     sb.Append(hashBytes[i].ToString("X2"));
                // }
                // return sb.ToString();
            }
        }

        public string GetRandomPassword(int length)
        {
            const string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

            StringBuilder sb = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = rnd.Next(chars.Length);
                sb.Append(chars[index]);
            }

            return sb.ToString();
        }

        public void SendMail(string subject, string to, string textMessage)
        {

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 465);
                client.Authenticate("mhdphp2022@gmail.com", "gsmswtjjdnyfhodu");
                var bodyBuilder = new BodyBuilder()
                {
                    HtmlBody = "<p> " + textMessage + " </p>"
                };

                var message = new MimeMessage()
                {
                    Body = bodyBuilder.ToMessageBody()

                };

                message.From.Add(new MailboxAddress("Mohammad Aloqlah", "mhdphp2022@gmail.com"));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;
                client.Send(message);
                client.Disconnect(true);
            }

        }


    }
}
