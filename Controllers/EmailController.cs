using ApnaTiffinService.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("Send")]
        public async Task<IActionResult> Send(string toEmail, string subject, string body)
        {
            var result = await _emailService.SendEmailAsync(toEmail, subject, body);
            return Ok(result);
        }
    }
}
