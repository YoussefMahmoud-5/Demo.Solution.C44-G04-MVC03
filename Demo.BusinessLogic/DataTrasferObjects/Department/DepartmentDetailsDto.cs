using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DataAccess.Models;

namespace Demo.BusinessLogic.DataTrasferObjects.Department
{
    public class DepartmentDetailsDto
    {
        ///public DepartmentDetailsDto(Department department)
        ///{
        ///    Id = department.Id;
        ///    Name = department.Name;
        ///    Code = department.Code;
        ///    Description = department.Description;
        ///    CreatedBy = department.CreatedBy;
        ///    LastModifiedBy = department.LastModifiedBy;
        ///    DateOfCreate = DateOnly.FromDateTime(department.CreatedOn ?? DateTime.Now);
        ///    IsDelete = department.IsDelete;
        ///}
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateOnly DateOfCreate { get; set; }
        public int LastModifiedBy { get; set; }
        public bool IsDelete { get; set; }
    }
}
