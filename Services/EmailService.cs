using ApnaTiffinService.Interfaces;

namespace ApnaTiffinService.Services
{
    public class EmailService : IEmailService
    {
        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            // Dummy email logic (same structure, no external SMTP required)
            await Task.Delay(200);
            return true;
        }
    }
}
