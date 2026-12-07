using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public record CurrencyCode
    {
        public string Value { get; }

        private static readonly HashSet<string> _supportedCodes = new HashSet<string>() { "USD", "TRY" };

        public CurrencyCode(string value)
        {
            value = value.ToUpperInvariant();

            if (!_supportedCodes.Contains(value))
                throw new ArgumentException("Only 'TRY' and 'USD' are supported currency codes.", nameof(value));

            Value = value;
        }

        public override string ToString() => Value;

        public static CurrencyCode FromString(string value) => new CurrencyCode(value);
        public static IEnumerable<string> GetSupportedCodes() => _supportedCodes;
        
        
    }
}
