using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace Ecommerce_Shop.PL.utils
{
    public class EmailSetting : IEmailSender
    {
        Task IEmailSender.SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("Abd.Amayrah2003@gmail.com", "hxqx mplr kqgm hrez")
            };

            return client.SendMailAsync(
                new MailMessage(from: "Abd.Amayrah2003@gmail.com",
                                to: email,
                                subject,
                                htmlMessage
                                )
                { IsBodyHtml=true});
        }
    }



}

