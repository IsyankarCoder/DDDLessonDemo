using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Common
{
    public record FirstName:Text
    {
        public FirstName(string value) 
            : base(value, 1, 50) { }
    }
}
