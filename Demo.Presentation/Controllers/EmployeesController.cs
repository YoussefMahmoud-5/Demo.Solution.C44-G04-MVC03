using Demo.BusinessLogic.DataTrasferObjects.Employee;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Demo.Presentation.ViewModels.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IDepartmentService departmentService;

        public EmployeesController(IEmployeeService employeeService,
                                   ILogger<EmployeesController> logger,
                                   IWebHostEnvironment env,
                                   IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _logger = logger;
            _env = env;
            this.departmentService = departmentService;
        }
        public IActionResult Index(string? EmployeeSearchName)
        {
            var employees = _employeeService.GetAllEmployees(EmployeeSearchName);
            return View(employees);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Departments"] = departmentService.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEditViewModel employeeVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var employeeDto = new CreatedEmployeeDto()
                    {
                        Name = employeeVM.Name,
                        IsActive = employeeVM.IsActive,
                        PhoneNumber = employeeVM.PhoneNumber,
                        Address = employeeVM.Address,
                        Email = employeeVM.Email,
                        Age = employeeVM.Age,
                        EmployeeType = employeeVM.EmployeeType,
                        Gender = employeeVM.Gender,
                        HiringDate = employeeVM.HiringDate,
                        Salary = employeeVM.Salary,
                        DepartmentId = employeeVM.DepartmentId,
                        Image = employeeVM.Image
                    };
                    var result = _employeeService.CreateEmployee(employeeDto);
                    if (result > 0)
                        return RedirectToAction(nameof(Index));
                    ModelState.AddModelError(string.Empty, "Can't Create Employee Rigth Now!");
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, "Can't Create Employee Rigth Now!");
                    else
                        _logger.LogError(ex.Message);

                }
            }
            return View(employeeVM);
        } 
        #endregion

        public IActionResult Details(int? id)
        {
            if (id is null)
                return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null)
                return NotFound();
            return View(employee);
        }

        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();
            return View( new CreateEditViewModel()
            {
                Name = employee.Name,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                Age = employee.Age,
                IsActive = employee.IsActive,
                Email = employee.Email,
                Salary = employee.Salary,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                DepartmentId = employee.DepartmentId,
               // Image = employee.Image
            });
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, CreateEditViewModel employeeVM)
        {
            if (id is null ) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var employeeDto = new UpdatedEmployeeDto()
                    {
                        Id = id.Value,
                        Name = employeeVM.Name,
                        Address = employeeVM.Address,
                        Age = employeeVM.Age,
                        PhoneNumber= employeeVM.PhoneNumber,
                        Email = employeeVM.Email,
                        EmployeeType = employeeVM.EmployeeType,
                        Gender = employeeVM.Gender,
                        Salary = employeeVM.Salary,
                        IsActive= employeeVM.IsActive,
                        HiringDate= employeeVM.HiringDate,
                        DepartmentId = employeeVM.DepartmentId,
                        Image = employeeVM.Image
                    };
                    var result = _employeeService.UpdateEmployee(employeeDto);
                    if (result > 0)
                        return RedirectToAction(nameof(Index));
                    else
                        ModelState.AddModelError(string.Empty, "Can't Edit Employee Now try Later");
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, ex.Message);
                    else
                        _logger.LogError(ex.Message);

                }
            }
            return View(employeeVM);


        } 
        #endregion

        public IActionResult Delete([FromRoute] int? id)
        {
            if (id is null) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var result = _employeeService.DeleteEmployee(id.Value);
                    if (result)
                        return RedirectToAction(nameof(Index));
                    else
                        _logger.LogError("Can't Delete Employee Now");
                }
                catch(Exception ex)
                {
                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, ex.Message);
                    else
                        _logger.LogError(ex.Message);
                }
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
