using EmployeeDAL.Data;
using EmployeeDAL.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDAL.Repository
{
    public class GenericRepository<T> : IGenericRepo<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task Create(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
            {
                throw new Exception("Employee not found");
            }
            entity.IsDeleted = true; 
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _dbSet.Where(x=> x.IsDeleted == false).ToListAsync();
        }

        public async Task<T> GetById(int id) 
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null && entity.IsDeleted == false)
            {
                return entity;
            }
            return null;
        }

        public async Task Update( T entity)
        {
          
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();

        }
    }
}
