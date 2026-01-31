using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace Quiz.Service
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendLink(string UserEmail, string token)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_configuration["MailSettings:SenderName"], _configuration["MailSettings:SenderEmail"]));
            email.To.Add(new MailboxAddress("", UserEmail));

            string resetLink = $"http://localhost:4200/update-password?token={token}";
            

            string body = $@"
    <html>
    <head>
        <style>
            body {{
                font-family: Arial, sans-serif;
                color: #333;
                background-color: #f4f7fc;
                margin: 0;
                padding: 20px;
            }}
            .container {{
                max-width: 600px;
                margin: 0 auto;
                background-color: #fff;
                padding: 30px;
                border-radius: 8px;
                box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            }}
            h1 {{
                color: #4CAF50;
            }}
            p {{
                font-size: 16px;
                line-height: 1.5;
            }}
            .link {{
                display: inline-block;
                padding: 12px 25px;
                background-color: #007bff;
                color: white;
                font-size: 16px;
                text-decoration: none;
                border-radius: 5px;
                margin-top: 20px;
            }}
            .link:hover {{
                background-color: #0056b3;
            }}
            .footer {{
                font-size: 14px;
                color: #777;
                margin-top: 30px;
                text-align: center;
            }}
        </style>
    </head>
    <body>
        <div class='container'>
            <h1>Hello,</h1>
            <p>You are receiving this email because we received a request to reset the password for your account.</p>
            <h4>To reset your password, click on the link below:</h4>
            <a href='{resetLink}' class='link'>Reset Password</a>
            <p><strong>Important:</strong> This link will only be valid for 5 minutes after you receive this email. After that, it will expire and you will need to request a new reset link.</p>
            <div class='footer'>
                <p>If you didn't request this, please ignore this email.</p>
            </div>
        </div>
    </body>
    </html>
";

            // Here defining the heading or title of the mail when the receiver get the mail 
            email.Subject = "Password Reset Link";

            var builder = new BodyBuilder
            {
                HtmlBody = body
            };
            using (var smtpClient = new SmtpClient())
            {
                // Connect to SMTP server Here third paremter is maily used for security purpose
                await smtpClient.ConnectAsync(_configuration["MailSettings:SmtpServer"], int.Parse(_configuration["MailSettings:SmtpPort"]), false);

                // Here we are authenticating this 
                await smtpClient.AuthenticateAsync(_configuration["MailSettings:SenderEmail"], _configuration["MailSettings:SenderPassword"]);

                // Send the email
                await smtpClient.SendAsync(email);

                // Disconnecting connection from the smtp server 
                await smtpClient.DisconnectAsync(true);
                return true;
            }
            return false;
        }

        public async Task<bool> SendEmailAsync(List<string>? emailList)
        {
            // Here we are using MimeMessage instance 
            var email = new MimeMessage();
            // Here we are setting the sender mail 
            email.From.Add(new MailboxAddress(_configuration["MailSettings:SenderName"], _configuration["MailSettings:SenderEmail"]));

            // Here I have to add all the email sending email 
            // Here we add the parcipientsEmail that tell that where to send the mail 
            // Here first pareamter is Name of the recipientEmail and second is email 
            //    email.To.Add(new MailboxAddress("", recipientEmail));
            //    email.To.Add(new MailboxAddress("", "goldenorharshoffical@gmail.com"));  // Passing empty string for name
            foreach (var v in emailList)
            {
                email.To.Add(new MailboxAddress("", v));
            }
            string body = $"<h1>Hello,</h1><p>This is an email sent to inform you that a new quiz is added go and take this!</p>";

            // Here defining the heading or title of the mail when the receiver get the mail 
            email.Subject = "New Quiz Added Here ";

            // Here we are creating the object that will be used to create/make the body of the email that we are sending 
            var builder = new BodyBuilder
            {
                HtmlBody = body
            };

            // Here we are mainly converting the body of the email in the suitable formate that we can assign 
            email.Body = builder.ToMessageBody();

            // Here we are creating the object 
            using (var smtpClient = new SmtpClient())
            {
                // Connect to SMTP server Here third paremter is maily used for security purpose
                await smtpClient.ConnectAsync(_configuration["MailSettings:SmtpServer"], int.Parse(_configuration["MailSettings:SmtpPort"]), false);

                // Here we are authenticating this 
                await smtpClient.AuthenticateAsync(_configuration["MailSettings:SenderEmail"], _configuration["MailSettings:SenderPassword"]);

                // Send the email
                await smtpClient.SendAsync(email);

                // Disconnecting connection from the smtp server 
                await smtpClient.DisconnectAsync(true);
                return true;
            }

        }
    }
}

