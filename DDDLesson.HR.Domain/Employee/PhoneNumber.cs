using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public record PhoneNumber
    {
        public string Value { get; }

        public PhoneNumber(string value)
        {
            //Guardı nı al 
            Value = value;
        }

        public override string ToString() => Value;

        public static implicit operator string(PhoneNumber text) => text.ToString();
        public static explicit operator PhoneNumber(string value) => new PhoneNumber(value);

    }


}
