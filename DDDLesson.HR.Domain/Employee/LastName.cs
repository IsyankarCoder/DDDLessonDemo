using DDDLesson.HR.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public record LastName:Text
    {
        public LastName(string value)
            : base(value, 1, 50) { }
    }
}
