using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public record EmailAddress
    {
        public string Value { get; }

        public EmailAddress(string value)
        {
            //Guardı nı al 
            Value = value;
        }

        public override string ToString() => Value;

        public static implicit operator string(EmailAddress text) => text.ToString();
        public static explicit operator EmailAddress(string value) => new EmailAddress(value);

    }


}
