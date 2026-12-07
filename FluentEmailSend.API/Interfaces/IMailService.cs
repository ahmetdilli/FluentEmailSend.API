namespace FluentEmailSend.API.Interfaces
{
    public interface IMailService
    {
        Task<bool> SendMailAsync(
       string to,
       string subject,
       string body,
       bool isHtml = true);
    }
}
