using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public record Text
    {
        public string Value { get; }

        public Text(string value)
        {
            //Guardı nı al 
            Value = value;
        }

        public override string ToString() => Value;

        public static implicit operator string(Text text) => text.ToString();
        public static explicit operator Text(string value) => new Text(value);


        
    }


}
