using DDDLesson.HR.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;
using DDDLesson.HR.Domain.Employee;
using Ardalis.GuardClauses;

namespace DDDLesson.HR.Domain.Department
{
    public sealed class Department
        :Entity
    {
        private readonly List<Employee.Employee> _employees = [];

        private Department(Guid id,DepartmentName departmentName)
            : base(id)
        {
            Guard.Against.Null(departmentName, nameof(departmentName));
            DepartmentName = departmentName;

        }
        public IReadOnlyCollection<Employee.Employee> GetEmployees() 
            => _employees.AsReadOnly();
        
        
        public DepartmentName DepartmentName { get; private set; }

    }
}
