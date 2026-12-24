using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MiniCrm.Domain.Enums;
using MiniCrm.Infrastructure.Notifications.Options;
using MailKit;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;


namespace MiniCrm.Infrastructure.Notifications.Providers
{
    public class SmtpEmailProvider : INotificationProvider
    {
        public ChannelType Channel => ChannelType.Email;

        public string Name => "Smtp";

        private readonly SmtpOptions _smtp;
        public SmtpEmailProvider(IOptions<SmtpOptions> smtp)
        {
            _smtp = smtp.Value;
        }

        public async Task<ProviderResult> SendAsync(NotificationMessage notificationMessage, CancellationToken cancellationToken)
        {

            try
            {
                var mail = new MimeMessage();
                mail.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromAddress));
                mail.To.Add(MailboxAddress.Parse(notificationMessage.Email));
                mail.Subject = notificationMessage.Subject ?? "MiniCRM";
                mail.Body = new TextPart("plain") { Text = notificationMessage.Body };

                using var client = new SmtpClient();

                await client.ConnectAsync(_smtp.Host, _smtp.Port, SecureSocketOptions.Auto, cancellationToken);

                if (_smtp.Password is not null)
                {
                    await client.AuthenticateAsync(_smtp.UserName, _smtp.Password, cancellationToken);
                }

                await client.SendAsync(mail, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return new ProviderResult(true, null);
            }
            catch (Exception ex)
            {
                return new ProviderResult(false, ex.Message);
            }
        }
    }
}
