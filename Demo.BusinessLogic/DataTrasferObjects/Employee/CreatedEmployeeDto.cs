using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Castle.DynamicProxy;
using Demo.DataAccess.Data.Migrations;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Microsoft.AspNetCore.Http;

namespace Demo.BusinessLogic.DataTrasferObjects.Employee
{
    public class CreatedEmployeeDto
    {
        [Required]
        [MaxLength(50,ErrorMessage ="Name Should Be less than 50 char")]
        [MinLength(3,ErrorMessage ="Name should Be at Least 3 char")]
        public string Name { get; set; } = null!;
        [Range(20,40)]
        public int? Age { get; set; }
        [RegularExpression("^[1-9]{1,3}-[a-zA-Z]{5,15}-[a-zA-Z]{5,15}-[a-zA-Z]{5,15}",
                            ErrorMessage ="Address Should Be Like 123-Street-City-Country")]
        public string? Address { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Display(Name = "Phone Number")]
        [Phone]
        public string? PhoneNumber { get; set; }
        [Display(Name = "Hiring Date")]
        public DateOnly HiringDate { get; set; }
        public Gender Gender { get; set; }
        [Display(Name = "Employee Type")]
        public EmployeeType EmployeeType { get; set; }
        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }
        public IFormFile? Image { get; set; }
    }
}
