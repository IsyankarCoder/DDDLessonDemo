using Ardalis.GuardClauses;
using DDDLesson.HR.Domain.Abstraction;
using DDDLesson.HR.Domain.Common;
using DDDLesson.HR.Domain.Employee.Events;
using DDDLesson.HR.Domain.Employee.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public  sealed class Employee
        : Entity
    {
        public Guid DepartmentId { get; private set; }

        /*Value Objects*/
        public FirstName FirstName { get; private set; }
        public LastName LastName { get; private set; }
        public EmailAddress EmailAddress { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }

        public DateTime DateOfBirth { get; private set; }
        public DateTime HireDate { get; private set; }
        public Salary Salary { get; private set; } 

        public EmployeeRole EmployeeRole { get; private set; }
            
        public EducationLevel EducationLevel { get; private set; }

        /*Factory Method Pattern*/
        public static Employee Create(Guid id,
                                       FirstName firstName,
                                       LastName lastName,
                                       EmailAddress emailAddress,
                                       PhoneNumber phoneNumber,
                                       DateTime dateOfBirth,
                                       DateTime hireDate, 
                                       EmployeeRole employeeRole,
                                       EducationLevel educationLevel,
                                       IBaseSalaryCalculator baseSalaryCalculator
                                       )
        {

            Guard.Against.Null(baseSalaryCalculator, nameof(baseSalaryCalculator));
            var salary = baseSalaryCalculator.Calculate(5, educationLevel);
            var employee = new Employee(Guid.NewGuid(),
                                        firstName,
                                        lastName,
                                        Guid.NewGuid(),
                                        emailAddress,
                                        phoneNumber,
                                        dateOfBirth,
                                        hireDate,
                                        salary,
                                        employeeRole,
                                        educationLevel);
                                        
            
            employee.RaiseDomainEvents(new EmployeeCreatedEvent(employee));
            return employee;
        }
        private Employee(Guid id,
                        FirstName firstName,
                        LastName lastName,
                        Guid departmentId,
                        EmailAddress emailAddress,
                        PhoneNumber phoneNumber,
                        DateTime dateOfBirth,
                        DateTime hireDate,
                        Salary salary,
                        EmployeeRole employeeRole,
                        EducationLevel educationLevel
                        )
            : base(id)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            DepartmentId = departmentId;
            EmailAddress = emailAddress;
            PhoneNumber = phoneNumber;
            Salary = salary;
            DateOfBirth = dateOfBirth;
            HireDate = hireDate;
            EmployeeRole = employeeRole;
            EducationLevel = educationLevel;
        }
    }
}
