using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Abstraction
{
    public interface IDomainEvent
        :INotification
    {

    }
}
