using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.EmployeeModule;

namespace Demo.DataAccess.Repositories.interfaces
{
    public interface IEmployeeRepository :IGenericRopository<Employee>
    {
        int Add(Employee employee);
        IEnumerable<Employee> GetAll(bool withTracking = false);
        Employee? GetById(int id);
        int Remove(Employee employee);
        int Update(Employee employee);
    }
}
