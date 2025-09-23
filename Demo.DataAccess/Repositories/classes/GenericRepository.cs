using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Demo.DataAccess.Repositories.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Demo.DataAccess.Repositories.classes
{
    public class GenericRepository<TEntity> :IGenericRopository<TEntity> where TEntity : BaseEntity
    {
        private ApplicationDbContext _applicationContext;
        // Context
        public GenericRepository(ApplicationDbContext context)
        {
            _applicationContext = context;
        }
        // Get By Id 
        public TEntity? GetById(int id)
        {
            var entity = _applicationContext.Set<TEntity>().Find(id);
            return entity;
        }
        // Get All
        public IEnumerable<TEntity> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _applicationContext.Set<TEntity>().Where(T => T.IsDelete != true).ToList();
            }
            return _applicationContext.Set<TEntity>().Where(T => T.IsDelete != true).AsNoTracking().ToList();
        }
        public IEnumerable<TResult> GetAll<TResult>(Expression<Func<TEntity, TResult>> selector)
        {
            return _applicationContext.Set<TEntity>().Where(E => E.IsDelete != true).Select(selector).ToList();
        }
        public IEnumerable<TEntity> GetAll(Expression<Func<TEntity,bool>> predicate)
        {
            return _applicationContext.Set<TEntity>().Where(predicate).ToList();
        }
        // Add
        public int Add(TEntity entity)
        {
            _applicationContext.Set<TEntity>().Add(entity);
            return _applicationContext.SaveChanges();
        }
        // Update
        public int Update(TEntity entity)
        {
            _applicationContext.Set<TEntity>().Update(entity);
            return _applicationContext.SaveChanges();
        }
        // Remove
        public int Remove(TEntity entity)
        {
            _applicationContext.Set<TEntity>().Remove(entity);
            return _applicationContext.SaveChanges();
        }

    }
}
