using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Host.Services
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
    }
}
