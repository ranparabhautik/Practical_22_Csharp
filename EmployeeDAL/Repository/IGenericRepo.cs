using EmployeeDAL.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDAL.Repository
{
    public interface IGenericRepo<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById (int id);
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(int id);
    }
}
