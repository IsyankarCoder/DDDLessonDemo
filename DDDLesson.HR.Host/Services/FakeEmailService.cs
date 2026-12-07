using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Host.Services
{
    public class FakeEmailService 
        : IEmailService
    {

        public async Task SendAsync(string to, string subject, string body)
        {
            Console.WriteLine($"[FAKE EMAIL] To :{to} , Subject {subject}, Body:{body}");
            return;
        }
    }
}
