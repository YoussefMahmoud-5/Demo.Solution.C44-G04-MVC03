using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Runtime;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Http;

namespace Demo.BusinessLogic.DataTrasferObjects.Employee
{
    public class EmployeeDeitalsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? Age { get; set; }
        public string?  Address { get; set; }
        public bool IsActive { get; set; }
        public decimal Salary { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly HiringDate { get; set; }
        public string Gender { get; set; } = null!;
        public string EmployeeType { get; set; } = null!;
        public int CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedon { get; set; }

        public int? DepartmentId { get; set; }
        [Display(Name="Department")]
        public string? DepartmentName { get; set; }
        public string? Image { get; set; }
    }
}
