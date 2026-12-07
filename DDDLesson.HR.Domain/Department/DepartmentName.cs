using DDDLesson.HR.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Department
{
    public record DepartmentName:Text
    {
         public DepartmentName(string value) : base(value, 1, 50) { }
    }
}
