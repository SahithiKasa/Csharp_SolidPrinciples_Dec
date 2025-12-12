using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_SoliPrinciples_Dec
{
    public interface IMessageService
    {
        void SendMessage(string message);
    }

    public class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }

    public class SmsService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }

    public class NotificationService
    {
        public IMessageService _messageService;

        public NotificationService(IMessageService messageService)
        {
            _messageService = messageService;  // Inject abstraction
        }

        public void Notify(string msg)
        {
            _messageService.SendMessage(msg);
        }
    }

    class Program5
    {
        static void Main()
        {
            IMessageService service = new EmailService();
            NotificationService notification = new NotificationService(service);
            notification.Notify("Hello User!");

            IMessageService smsService = new SmsService();
            NotificationService notification1 = new NotificationService(smsService);
            notification1.Notify("Hello User msg seng via sms!");

        }

    }

}

