using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    /*
     protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Employee>().OwnsOne(employee => employee.Salary, salary =>
    {
        salary.Property(x => x.Amount)
            .HasColumnName("SalaryAmount")
            .HasPrecision(18, 2);

        salary.Property(x => x.CurrencyCode)
            .HasColumnName("SalaryCurrencyCode")
            .HasMaxLength(3);
    });
}
     
     */
    public record Salary
    {
        public decimal Amount {  get; }
        public CurrencyCode CurrencyCode { get; }

        private Salary() { } //Ef core için 
        public Salary(decimal amount, string currencyCode)
        {
           

            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            CurrencyCode = CurrencyCode.FromString(currencyCode);
            Amount = amount;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString() => $"{Amount} {CurrencyCode}";
        
    }
}
