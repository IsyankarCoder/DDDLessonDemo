using Ardalis.GuardClauses;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Common
{
    public record Text
    {
        public string Value { get; }

        public Text(string value, int minLength = 1, int maxLength = 100)
        {
            Guard.Against.NullOrWhiteSpace(value, nameof(value));
            Guard.Against.OutOfRange(value.Length, nameof(value), minLength, maxLength);
            Value = value;
        }

        public override string ToString() => Value;

        public static implicit operator string(Text text) => text.ToString();
        public static explicit operator Text(string value) => new Text(value);


        
    }


}
