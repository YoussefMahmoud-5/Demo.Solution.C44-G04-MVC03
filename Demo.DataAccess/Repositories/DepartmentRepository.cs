using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Demo.DataAccess.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private ApplicationDbContext _applicationContext;
        // Context
        public DepartmentRepository(ApplicationDbContext context)
        {
            _applicationContext = context;
        }
        // Get By Id 
        public Department? GetById(int id)
        {
            var department = _applicationContext.Departments.Find(id);
            return department;
        }
        // Get All
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _applicationContext.Departments.ToList();
            }
            return _applicationContext.Departments.AsNoTracking().ToList();
        }
        // Add
        public int Add(Department department)
        {
            _applicationContext.Departments.Add(department);
            return _applicationContext.SaveChanges();
        }
        // Update
        public int Update(Department department)
        {
            _applicationContext.Departments.Update(department);
            return _applicationContext.SaveChanges();
        }
        // Remove
        public int Remove(Department department)
        {
            _applicationContext.Departments.Remove(department);
            return _applicationContext.SaveChanges();
        }
    }
}
