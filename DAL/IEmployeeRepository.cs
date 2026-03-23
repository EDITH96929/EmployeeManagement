using System.Collections.Generic;
using EmployeeManagement.ENTITY;

namespace EmployeeManagement.DAL
{
    public interface IEmployeeRepository
    {
        void Insert(Employee emp);
        void Update(Employee emp);
        void Delete(int id);
        List<Employee> GetAll();
        Employee GetById(int id);
    }
}