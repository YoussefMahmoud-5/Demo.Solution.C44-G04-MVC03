using System.Net;
using System.Net.Mail;

namespace Demo.Presentation.Utilites
{
    public static class EmailSettings
    {
        public static void SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("ym01553646443@gmail.com", "cziyqdzuqzdjdcva");
            client.Send("ym01553646443@gmail.com",email.To,email.Subject,email.Body);
        }
    }
}
