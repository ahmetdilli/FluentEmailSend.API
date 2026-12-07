using FluentEmail.Core;
using FluentEmailSend.API.Interfaces;

namespace FluentEmailSend.API.Services
{
    public class MailService : IMailService
    {
        private readonly ILogger _logger;
        public IFluentEmail _fluentEmail { get; }
        public MailService(IFluentEmail fluentEmail, ILogger logger)
        {
            _fluentEmail = fluentEmail;
            _logger = logger;
        }

        public async Task<bool> SendMailAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                var response = await _fluentEmail
                    .To(to)
                    .Subject(subject)
                    .Body(body, isHtml)
                    .SendAsync();

                if (!response.Successful)
                {
                    _logger.LogError(
                        "Mail gönderilemedi. Hatalar: {Errors}",
                        string.Join(", ", response.ErrorMessages));

                    return false;
                }

                _logger.LogInformation(
                    "Mail başarıyla gönderildi. Alıcı: {To}",
                    to);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Mail gönderimi sırasında hata oluştu.");

                return false;
            }
        }
    }
}
