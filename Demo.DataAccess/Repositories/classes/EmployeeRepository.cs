using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Repositories.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Demo.DataAccess.Repositories.classes
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
