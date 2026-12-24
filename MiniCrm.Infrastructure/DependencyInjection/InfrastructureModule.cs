using Autofac;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Application.Notifications.Channels;
using MiniCrm.Application.Notifications.Providers;
using MiniCrm.Application.Storage;
using MiniCrm.Infrastructure.Notifications.Channels;
using MiniCrm.Infrastructure.Notifications.Providers;
using MiniCrm.Infrastructure.Repositories;
using MiniCrm.Infrastructure.Storage;

namespace MiniCrm.Infrastructure.DependencyInjection
{
    public class InfrastructureModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ContactRepository>().As<IContactRepository>().InstancePerLifetimeScope();
            builder.RegisterType<EmailNotificationChannel>().As<INotificationChannel>().InstancePerLifetimeScope();
            builder.RegisterType<SmsNotificationChannel>().As<INotificationChannel>().InstancePerLifetimeScope();
            builder.RegisterType<ViberNotificationChannel>().As<INotificationChannel>().InstancePerLifetimeScope();
            builder.RegisterType<WebhookNotificationChannel>().As<INotificationChannel>().InstancePerLifetimeScope();
            builder.RegisterType<SmtpEmailProvider>().As<INotificationProvider>();
            builder.RegisterType<NotificationProviderFactory>().As<INotificationProviderFactory>();
            // SingleInstance: one TableClient for the whole app (it is thread-safe and remembers that the table exists).
            builder.RegisterType<TableNotificationRepository>().As<INotificationRepository>().SingleInstance();
        }
    }
}
