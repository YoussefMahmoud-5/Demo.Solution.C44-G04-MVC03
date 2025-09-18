using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Demo.BusinessLogic.DataTrasferObjects.Department;
using Demo.DataAccess.Models.DepartmentModule;

namespace Demo.BusinessLogic.Factories
{
    public static class DepartmentFactory
    {
        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department department)
        {
            return new DepartmentDetailsDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreatedBy = department.CreatedBy,
                LastModifiedBy = department.LastModifiedBy,
                DateOfCreate = DateOnly.FromDateTime(department.CreatedOn ?? DateTime.Now),
                IsDelete = department.IsDelete,
            };
        }

        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            return new DepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateOfCreate = DateOnly.FromDateTime(department.CreatedOn ?? DateTime.Now)
            };
        }

        public static Department ToEntity(this CreateDepartmentDto departmentCreated)
        {
            return new Department()
            {
                Code = departmentCreated.Code,
                Name = departmentCreated.Name,
                Description = departmentCreated.Description,
                CreatedOn = departmentCreated.DateOfCreate.ToDateTime(new TimeOnly())
            };
        }

        public static Department ToEntity(this UpdatedDepartmentDto updateDepartment)
        {
            return new Department()
            {
                Id = updateDepartment.Id,
                Code = updateDepartment.Code,
                Name = updateDepartment.Name,
                Description = updateDepartment.Description,
                CreatedOn = updateDepartment.DateOfCreate.ToDateTime(new TimeOnly())
            };
        }

    }
}
