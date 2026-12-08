using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee.Services
{
    public interface IBaseSalaryCalculator
    {
        Salary Calculate(int yearsOfExperience, EducationLevel educationLevel);
    }
}
