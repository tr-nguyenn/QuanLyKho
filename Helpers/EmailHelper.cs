using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace Helpers
{
    public class EmailHelper
    {
        public static string SendOTP(string toEmail)
        {
            string otp = new Random().Next(10000, 99999).ToString();

            MailMessage mail = new MailMessage("nguyennttd01427@gmail.com", toEmail, "Mã xác thực OTP", $"Mã OTP là: {otp}");
            SmtpClient client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("nguyennttd01427@gmail.com", @"uhjb hzjd bpdk mfwn"),
                EnableSsl = true,
            };

            client.Send(mail);
            return otp;
        }
    }
}

