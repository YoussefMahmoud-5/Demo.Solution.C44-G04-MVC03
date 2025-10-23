using System.Runtime;
using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.Shared;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Demo.DataAccess.Models.EmployeeModule
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int? Age { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public decimal Salary { get; set; }
        public string?  Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime HiringDate { get; set; }
        //Gender ==> [Male , Female]
        public Gender Gender { get; set; }
        //EmployeeType ==> [PartTime , FullTime]
        public EmployeeType EmployeeType { get; set; }

        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
        public string? Image { get; set; }
    }
}
