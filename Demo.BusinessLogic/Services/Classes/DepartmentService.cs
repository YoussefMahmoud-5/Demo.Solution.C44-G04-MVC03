using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.BusinessLogic.DataTrasferObjects.Department;
using Demo.BusinessLogic.Factories;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models;
using Demo.DataAccess.Repositories.interfaces;

namespace Demo.BusinessLogic.Services.Classes
{
    public class DepartmentService : IDepartmentService
    {
        private IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public IEnumerable<DepartmentDto> GetAll()
        {
            var department = _departmentRepository.GetAll();
            var departmentToReturn = department.Select(D => D.ToDepartmentDto());
            return departmentToReturn;
        }

        public DepartmentDetailsDto? GetById(int id)
        {
            var department = _departmentRepository.GetById(id);
            // Manual Mapping 
            // Auto Mapper
            // Constructor Mapping
            //return department == null ? null : new DepartmentDetailsDto(department);

            // Extention Method

            return department == null ? null : department.ToDepartmentDetailsDto();
        }

        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            return _departmentRepository.Add(departmentDto.ToEntity());
        }

        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            return _departmentRepository.Update(departmentDto.ToEntity());
        }

        public bool DeleteDepartment(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department == null)
            {
                return false;
            }
            var Result = _departmentRepository.Remove(department);
            return Result > 0;
        }
    }
}
