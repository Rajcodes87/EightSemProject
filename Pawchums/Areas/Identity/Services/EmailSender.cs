using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Pawchums.Areas.Identity.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        public AuthMessageSenderOptions Options { get; }

        public EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor, ILogger<EmailSender> logger)
        {
            Options = optionsAccessor.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            if (string.IsNullOrEmpty(Options.SendGridKey))
            {
                throw new Exception("Null SendGridKey");
            }
            await Execute(Options.SendGridKey, subject, message, toEmail);
        }

        public async Task Execute(string apiKey, string subject, string message, string toEmail)
        {
            var client = new SendGridClient(apiKey);
            var msg = new SendGridMessage()
            {
                From = new EmailAddress("rajneupane635@gmail.com", "Pawchums"),
                Subject = subject,
                PlainTextContent = message,
                HtmlContent = message
            };
            msg.AddTo(new EmailAddress(toEmail));
            msg.SetClickTracking(false, false);

            try
            {
                var response = await client.SendEmailAsync(msg);

                // Log only on success or failure
                if (response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    _logger.LogInformation($"Email to {toEmail} sent successfully!");
                }
                else
                {
                    _logger.LogError($"Failed to send email to {toEmail}. Status code: {response.StatusCode}");
                    var responseBody = await response.Body.ReadAsStringAsync();
                    _logger.LogError($"Response body: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occurred while sending email to {toEmail}: {ex.Message}");
            }
        }
    }
}
