using Autofac;
using MiniCrm.Application.Contacts.CreateContact;
using MiniCrm.Application.Contacts.DeleteContact;
using MiniCrm.Application.Contacts.GetContactById;
using MiniCrm.Application.Contacts.GetContacts;
using MiniCrm.Application.Contacts.UpdateContact;
using MiniCrm.Application.Notifications.GetMetrics;
using MiniCrm.Application.Notifications.GetNotificationHistory;
using MiniCrm.Application.Notifications.SendNotification;

namespace MiniCrm.Application.DependencyInjection
{
    public class ApplicationModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<CreateContactHandler>();
            builder.RegisterType<DeleteContactHandler>();
            builder.RegisterType<GetContactByIdHandler>();
            builder.RegisterType<GetContactsHandler>();
            builder.RegisterType<UpdateContactHandler>();
            builder.RegisterType<SendNotificationHandler>();
            builder.RegisterType<GetNotificationHistoryHandler>();
            builder.RegisterType<GetMetricsHandler>();
        }
    }
}
