using DDDLesson.HR.Domain.Employee.Events;
using DDDLesson.HR.Host.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Host.Handlers
{
    public class SendWelcomeEmailHandler 
        : INotificationHandler<EmployeeCreatedEvent>
    {
        private readonly IEmailService _emailService;
        public SendWelcomeEmailHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public async Task Handle(EmployeeCreatedEvent notification, CancellationToken cancellationToken)
        {
            var employee = notification.Employee;

            await _emailService.SendAsync(employee.EmailAddress, "Welcome!", $"Hello moruk {employee.FirstName} sana bu ga da mayiş {employee.Salary}");
        }
    }
}
