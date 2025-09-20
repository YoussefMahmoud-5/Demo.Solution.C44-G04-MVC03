using Demo.BusinessLogic.DataTrasferObjects.Employee;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.EmployeeModule;
using Demo.DataAccess.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(IEmployeeService employeeService,
                                   ILogger<EmployeesController> logger,
                                   IWebHostEnvironment env)
        {
            _employeeService = employeeService;
            _logger = logger;
            _env = env;
        }
        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreatedEmployeeDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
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
            return View(employeeDto);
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
            return View(new UpdatedEmployeeDto()
            {
                Id = id.Value,
                Name = employee.Name,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                Age = employee.Age,
                IsActive = employee.IsActive,
                Email = employee.Email,
                Salary = employee.Salary,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType)
            });
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, UpdatedEmployeeDto employeeDto)
        {
            if (id is null || id != employeeDto.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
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
            return View(employeeDto);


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
