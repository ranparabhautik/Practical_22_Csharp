using EmployeeDAL.Model.DTOs;
using Practical_22.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDAL.Services
{
    public interface IEmployeeService
    {
        
        Task<object> GetEmployee(int? id);
        Task CreateEmployee(EmployeeDTO dto);
        Task UpdateEmployee(EmployeeDTO dto);
        Task DeleteEmployee(int id);
    }
}
