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
        private IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<DepartmentDto> GetAll()
        {
            var department = _unitOfWork.DepartmentRepository.GetAll();
            var departmentToReturn = department.Select(D => D.ToDepartmentDto());
            return departmentToReturn;
        }

        public DepartmentDetailsDto? GetById(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            // Manual Mapping 
            // Auto Mapper
            // Constructor Mapping
            //return department == null ? null : new DepartmentDetailsDto(department);

            // Extention Method

            return department == null ? null : department.ToDepartmentDetailsDto();
        }

        public int AddDepartment(CreateDepartmentDto departmentDto)
        {
            _unitOfWork.DepartmentRepository.Add(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            _unitOfWork.DepartmentRepository.Update(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        public bool DeleteDepartment(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            if (department == null) return false;

            _unitOfWork.DepartmentRepository.Remove(department);
            var Result = _unitOfWork.SaveChanges();
            return Result > 0;
        }
    }
}
