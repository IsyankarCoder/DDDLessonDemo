using Ardalis.GuardClauses;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee.Services
{
    public class BaseSalaryCalculator 
         : IBaseSalaryCalculator
    {
        private const string DefaultCurrency = "USD";
        public BaseSalaryCalculator() { }
        public Salary Calculate(int yearsOfExperience, EducationLevel educationLevel)
        {
            Guard.Against.Negative(yearsOfExperience, nameof(yearsOfExperience));
            decimal baseAmount = educationLevel switch
            {
                EducationLevel.HighSchool => 30000,
                EducationLevel.Bachelor => 40000,
                EducationLevel.Master => 50000,
                EducationLevel.Doctorate => 60000,
                _ => throw new ArgumentException(nameof(educationLevel))
            };

            decimal experienceBonus = yearsOfExperience * 1000;
            decimal total = baseAmount + experienceBonus;

            return new Salary(total, DefaultCurrency);
        }
    }
}
