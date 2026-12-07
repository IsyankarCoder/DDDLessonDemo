using DDDLesson.HR.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee.Events
{
    public record EmployeeCreatedEvent(Employee Employee) : IDomainEvent;
}
