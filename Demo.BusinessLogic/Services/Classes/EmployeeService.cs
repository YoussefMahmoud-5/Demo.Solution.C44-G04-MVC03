using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Demo.BusinessLogic.DataTrasferObjects.Employee;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Repositories.interfaces;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public EmployeeService(IUnitOfWork unitofwork,
                               IAttachmentService attachmentService,
                               IMapper mapper)
        {
            _unitOfWork = unitofwork;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }
        public IEnumerable<EmployeeDto> GetAllEmployees(string? SearchName, bool withTracking = false)
        {
            ///var employees = _employeeRepository.GetAll(E => new EmployeeDto()
            ///{
            ///    Id = E.Id,
            ///    Name = E.Name,
            ///    Age = E.Age,
            ///    Salary = E.Salary
            ///}).Where(E => E.Age>24);
            ///return employees;

            //var employees = _employeeRepository.GetAll(withTracking);
            IEnumerable<Employee> employees;
            if (string.IsNullOrWhiteSpace(SearchName))
            {
                 employees = _unitOfWork.EmployeeRepository.GetAll(withTracking);
            }
            else
            {
                 employees = _unitOfWork.EmployeeRepository.GetAll(E => E.Name.ToLower().Contains(SearchName.ToLower()));
            }
                var employeetoReturn = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
            ///var employeetoReturn = employees.Select(E => new EmployeeDto(){
            ///    Id=E.Id,
            ///    Name=E.Name,
            ///    Age=E.Age,
            ///    IsActive=E.IsActive,
            ///    Email=E.Email,
            ///    Salary=E.Salary,
            ///    Gender = E.Gender.ToString(),
            ///    EmployeeType = E.EmployeeType.ToString()
            ///});
            return employeetoReturn;
        }

        public EmployeeDeitalsDto? GetEmployeeById(int id)
        {
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            return employee is null ? null : _mapper.Map<Employee, EmployeeDeitalsDto>(employee);
            ///return employee is null ? null :new EmployeeDeitalsDto()
            ///{
            ///    Id = employee.Id,
            ///    Name = employee.Name,
            ///    Age = employee.Age,
            ///    IsActive = employee.IsActive,
            ///    Email = employee.Email,
            ///    Salary = employee.Salary,
            ///    Address = employee.Address,
            ///    PhoneNumber = employee.PhoneNumber,
            ///    HiringDate = DateOnly.FromDateTime(employee.HiringDate),
            ///    Gender = employee.Gender.ToString(),
            ///    EmployeeType = employee.EmployeeType.ToString(),
            ///    CreatedBy = employee.CreatedBy,
            ///    CreatedOn = employee.CreatedOn,
            ///    LastModifiedBy = employee.LastModifiedBy,
            ///    LastModifiedon = employee.LastModifiedon
            ///};
        }

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<CreatedEmployeeDto, Employee>(employeeDto);
            if(employeeDto.Image is not null)
            {
                employee.Image = _attachmentService.Uploade(employeeDto.Image,"Images");
            }
            _unitOfWork.EmployeeRepository.Add(employee);
           return _unitOfWork.SaveChanges();
        }
        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            /// 1. Get employee from DB
            var employee = _unitOfWork.EmployeeRepository.GetById(employeeDto.Id);
            if (employee is null) return 0; // or throw exception
            /// 2. Map updated fields (except Image)
            _mapper.Map(employeeDto, employee);
            /// 3. Handle image upload
            if (employeeDto.Image is not null)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(employee.Image))
                {
                    _attachmentService.Delete("Images",employee.Image);
                }
                // Upload new one
                employee.Image = _attachmentService.Uploade(employeeDto.Image, "Images");
            }
            // 4. Update + Save
            _unitOfWork.EmployeeRepository.Update(employee);
            return _unitOfWork.SaveChanges();
            
            //var employee = _mapper.Map<UpdatedEmployeeDto, Employee>(employeeDto);
            //if (employeeDto.Image is not null)
            //{
            //    employee.Image = _attachmentService.Uploade(employeeDto.Image, "Images");
            //}
            //_unitOfWork.EmployeeRepository.Update(employee);
            //return _unitOfWork.SaveChanges();
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            if(employee is null) return false;
            //Soft Delete
            employee.IsDelete = true;
             _unitOfWork.EmployeeRepository.Update(employee);
            var result =_unitOfWork.SaveChanges();
            return result > 0 ? true : false;

            ///Hard Delete
            ///var result = _employeeRepository.Remove(employee);
            ///return result > 0 ? true : false;
        }


    }
}
