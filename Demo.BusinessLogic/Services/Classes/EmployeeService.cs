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
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository employeeRepository,
                               IMapper mapper)
        {
            _employeeRepository = employeeRepository;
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
                 employees = _employeeRepository.GetAll(withTracking);
            }
            else
            {
                 employees = _employeeRepository.GetAll(E => E.Name.ToLower().Contains(SearchName.ToLower()));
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
            var employee = _employeeRepository.GetById(id);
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
            var employee = _mapper.Map<CreatedEmployeeDto,Employee>(employeeDto);
            return _employeeRepository.Add(employee);
        }
        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<UpdatedEmployeeDto,Employee>(employeeDto);
            return _employeeRepository.Update(employee);
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if(employee is null) return false;
            //Soft Delete
            employee.IsDelete = true;
            var result = _employeeRepository.Update(employee);
            return result > 0 ? true : false;

            ///Hard Delete
            ///var result = _employeeRepository.Remove(employee);
            ///return result > 0 ? true : false;
        }


    }
}
