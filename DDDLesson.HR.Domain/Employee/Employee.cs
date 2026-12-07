using DDDLesson.HR.Domain.Abstraction;
using DDDLesson.HR.Domain.Employee.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Employee
{
    public class Employee
        : Entity
    {
        public Guid DepartmentId { get; private set; }

        /*Value Objects*/
        public Text FirstName { get; private set; }
        public Text LastName { get; private set; }
        public EmailAddress EmailAddress { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }

        public DateTime DateOfBirth { get; private set; }
        public DateTime HireDate { get; private set; }
        public Salary Salary { get; private set; } 

        /*Factory Method Pattern*/
        public static Employee Create(Guid id,
                                       Text firstName,
                                       Text lastName,
                                       EmailAddress emailAddress,
                                       PhoneNumber phoneNumber,
                                       DateTime dateOfBirth,
                                       DateTime hireDate,
                                       Salary salary)
        {
            var employee = new Employee(Guid.NewGuid(),
                                        firstName,
                                        lastName,
                                        Guid.NewGuid(),
                                        emailAddress,
                                        phoneNumber,
                                        dateOfBirth,
                                        hireDate,
                                        salary);
            
            employee.RaiseDomainEvents(new EmployeeCreatedEvent(employee));
            return employee;
        }
        private Employee(Guid id,
                        Text firstName,
                        Text lastName,
                        Guid departmentId,
                        EmailAddress emailAddress,
                        PhoneNumber phoneNumber,
                        DateTime dateOfBirth,
                        DateTime hireDate,
                        Salary salary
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
        }
    }
}
