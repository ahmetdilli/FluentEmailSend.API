using FluentEmailSend.API.Interfaces;
using FluentEmailSend.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace FluentEmailSend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly IMailService _mailService;

        public SendMailController(IMailService mailService)
        {
            _mailService = mailService;
        }
        /*
        Örnek bir POST isteği için JSON gövdesi:
        {
          "to": "test@gmail.com",
          "subject": "FluentEmail Aspire Test",
          "body": "<h1>Merhaba!</h1><p>FluentEmail ile ilk mailimi gönderdim.</p>",
          "isHtml": true
        }
        */
        [HttpPost("send-fluent-email")]
        public async Task<IActionResult> SendMailByFluentEmail([FromBody] SendMailRequest mailRequest)
        {
            var result = await _mailService.SendMailAsync(mailRequest.To, mailRequest.Subject, mailRequest.Body, true);

            if (!result)
            {
                return StatusCode(StatusCodes.Status502BadGateway, "Mail Gönderimi başarısız oldu!");
            }

            return Ok(new
            {
                Success = true,
                Message = "Mail Gönderimi başarılı oldu!"
            });
        }
       
        [HttpPost("send-email")]
        public async Task<IActionResult> SendFluentEmail([FromBody] SendMailRequest mailRequest)
        {
            var result = await _mailService.SendMailAsync(mailRequest.To, mailRequest.Subject, mailRequest.Body, true);

            if (!result)
            {
                return StatusCode(StatusCodes.Status502BadGateway, "Mail Gönderimi başarısız oldu!");
            }

            return Ok(new
            {
                Success = true,
                Message = "Mail Gönderimi başarılı oldu!"
            });
        }
    }
}
