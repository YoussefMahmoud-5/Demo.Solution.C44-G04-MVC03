using Demo.BusinessLogic.DataTrasferObjects;
using Demo.BusinessLogic.DataTrasferObjects.Department;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.Presentation.ViewModels.Departments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger;
        private readonly IWebHostEnvironment _env;

        public DepartmentController(IDepartmentService departmentService 
                                    ,ILogger<DepartmentController> logger
                                    ,IWebHostEnvironment env)
        {
            _departmentService = departmentService;
            _logger = logger;
            _env = env;
        }
        public IActionResult Index()
        {
            ViewData["Message"] =new DepartmentDto() { Name = "Hello From View Date" };
            ViewBag.Message=new DepartmentDto() { Name = "Hello From View Bag" };
            var department = _departmentService.GetAll();
            return View(department);
        }
        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DepartmentViewModel departmentVM)
        {
            if (!ModelState.IsValid)
            {
                return View(departmentVM);
            }
            string message = string.Empty;
            try
            {
                var departmentDto = new CreateDepartmentDto()
                {
                    Name = departmentVM.Name,
                    Code = departmentVM.Code,
                    Description = departmentVM.Description,
                    DateOfCreate = departmentVM.DateOfCreate
                };
                var result = _departmentService.AddDepartment(departmentDto);
                if (result > 0)
                    message = "Department Created Successfully :)";
                else
                {
                    message = "Department Cann't be Created Now , try again later ):";
                }
                TempData["Message"] = message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                if (_env.IsDevelopment())
                {
                    message = ex.Message;
                    return View(departmentVM);
                }
                else
                {
                    message = "Department Cann't be Created";
                    return View("Error", message);
                }
            }
        }
        #endregion

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(id is null)
            {
                return BadRequest();
            }
            var department = _departmentService.GetById(id.Value);
            if(department is null)
            {
                return NotFound();
            }
            return View(department);
        }

        #region Edits
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            var department = _departmentService.GetById(id.Value);
            if (department is null)
            {
                return NotFound();
            }
            return View(new DepartmentViewModel()
            {
                Code = department.Code,
                Name = department.Name,
                Description = department.Description,
                DateOfCreate = department.DateOfCreate
            });
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int id, DepartmentViewModel departmentVM)
        {
            if (!ModelState.IsValid)
            {
                return View(departmentVM);
            }
            var message = string.Empty;
            try
            {
                var result = _departmentService.UpdateDepartment(new UpdatedDepartmentDto
                {
                    Id = id,
                    Code = departmentVM.Code,
                    Name = departmentVM.Name,
                    DateOfCreate = departmentVM.DateOfCreate,
                    Description = departmentVM.Description
                });
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message = "Department Cann't be Updated Now";
                }
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "Department Cann't be Updated Now";
            }
            return View(departmentVM);
        }
        #endregion

        #region Delete
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            var department = _departmentService.GetById(id.Value);
            if (department is null)
            {
                return NotFound();
            }
            return View(department);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var message = string.Empty;
            try
            {
                var result = _departmentService.DeleteDepartment(id);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    message = "an Error Happen when Delete The Department";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                message = _env.IsDevelopment() ? ex.Message : "an Error Happen when Delete The Department";
            }
            return View(nameof(Index));
        } 
        #endregion


    }
}
