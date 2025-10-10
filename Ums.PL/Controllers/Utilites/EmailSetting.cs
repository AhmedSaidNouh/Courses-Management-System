using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Net.Mail;

namespace Ums.PL.Controllers.Utilites
{
    public static class EmailSetting
    {
        public static void SemdEmail(EmailDetails EmailDetais, IConfiguration _configration)
        {
            var Port = _configration.GetSection("Email")["Port"];
            var Host = _configration.GetSection("Email")["Host"];
            var Password = _configration.GetSection("Email")["Password"];
            var Email = _configration.GetSection("Email")["Email"];
        var client =new SmtpClient(Host, int.Parse( Port!));
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(Email,Password);
            client.Send(Email!, EmailDetais.To, EmailDetais.Subject, EmailDetais.Body);
        }
    }
}
