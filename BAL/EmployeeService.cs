using System;
using System.Collections.Generic;
using EmployeeManagement.DAL;
using EmployeeManagement.ENTITY;

namespace EmployeeManagement.BAL
{
    public class EmployeeService
    {
        IEmployeeRepository repo = new EmployeeRepository();

        public void AddEmployee(Employee emp)
        {
            repo.Insert(emp);
        }

        public void UpdateEmployee(Employee emp)
        {
            repo.Update(emp);
        }

        public void DeleteEmployee(int id)
        {
            repo.Delete(id);
        }

        public List<Employee> GetAllEmployees()
        {
            return repo.GetAll();
        }

        public Employee GetEmployeeById(int id)
        {
            return repo.GetById(id);
        }

        internal void UpdateEmployee(VIEW.Employee emp)
        {
            throw new NotImplementedException();
        }

        internal void AddEmployee(VIEW.Employee emp)
        {
            throw new NotImplementedException();
        }
    }
}