using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.EmployeeDTOS;
using BLL.Services.Classes;
using BLL.Services.Interfaces;
using BLL.ViewModels.DepartmentVeiwModel;
using DAL.Models.DepartmentModule;
using Demo.Presentation.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Demo.Presenttation.Controllers
{
    public class EmployeeController(IEmployeeService employeeService, IWebHostEnvironment environment, ILogger<EmployeeController> logger, IDepartmentServices departmentServices) : Controller
    {
        private readonly IEmployeeService _employeeService = employeeService;
        private readonly IWebHostEnvironment _environment = environment;
        private readonly ILogger _logger = logger;
        private readonly IDepartmentServices _departmentServices = departmentServices;

        #region Index
        public IActionResult Index()
        {
            var Employees = _employeeService.GetAllEmployees(false);
            return View(Employees);
        }
        #endregion

        #region Create

        [HttpGet]

        public IActionResult Create()
        {
            var Model = new EmployeeViewModel()
            {

                Departments = _departmentServices.GetAllDepartment().Select(d => new SelectListItem
                {
                    Value = d.DeptId.ToString(),
                    Text = d.Name
                })
            };
            return View(Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeViewModel EmployVM)
        {
            if (ModelState.IsValid)
            {


                try
                {
                    var employeeDto = new CreatedEmployeeDto()
                    {
                        Name = EmployVM.Name,
                        Age = EmployVM.Age,
                        Address = EmployVM.Address,
                        Salary = EmployVM.Salary,
                        IsActive = EmployVM.IsActive,
                        Email = EmployVM.Email,
                        PhoneNumber = EmployVM.PhoneNumber,
                        HiringDate = EmployVM.HiringDate,
                        Gender = EmployVM.EmpGender,
                        EmployeeTypes = EmployVM.EmployeeTypes,
                        DepartmentId = EmployVM.DepartmentId,
                        Image = EmployVM.Image
                    };

                    int Result = _employeeService.CreateEmployee(employeeDto);

                    if (Result > 0)
                    {
                        return RedirectToAction(nameof(Index));

                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee Cannot Be Created !!");

                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)

                {
                    //Development
                    if (_environment.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                    }
                    //Deployment
                }

            }
            if (!ModelState.IsValid)
            {
                var Errors = ModelState.Values.SelectMany(E => E.Errors).Select(E => E.ErrorMessage).ToList();

                ViewBag.Errors = Errors;

                EmployVM.Departments = departmentServices.GetAllDepartment().Select(d => new SelectListItem
                {
                    Value = d.DeptId.ToString(),
                    Text = d.Name
                });

            }

            return View(EmployVM);
        }
        #endregion


        #region Details
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();
            return View(employee);

        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();//400
            }
            var Emp = _employeeService.GetEmployeeById(id.Value);
            if (Emp is null) return NotFound();//404
            var employeeView = new EmployeeViewModel()
            {
                Age = Emp.Age,
                Salary = Emp.Salary,
                Address = Emp.Address,
                Email = Emp.Email,
                EmployeeTypes = Emp.EmpType,
                EmpGender = Emp.EmpGender,
                HiringDate = Emp.HiringDate,
                Name = Emp.Name,
                PhoneNumber = Emp.PhoneNumber,
                IsActive = Emp.IsActive,
                DepartmentId = Emp.DepartmentId,

            };
            employeeView.Departments = _departmentServices.GetAllDepartment().Select(d => new SelectListItem
            {
                Value = d.DeptId.ToString(),
                Text = d.Name,
                Selected = d.DeptId == Emp.DepartmentId
            });
            return View(employeeView);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeView)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                employeeView.Departments = _departmentServices.GetAllDepartment().Select(d => new SelectListItem
                {
                    Value = d.DeptId.ToString(),
                    Text = d.Name,
                    Selected = d.DeptId == employeeView.DepartmentId
                });
                return View(employeeView);
            }
            try
            {
                var employeeDto = new UpdatedEmployeeDto()
                {
                    Id= id.Value,
                    Name = employeeView.Name,
                    Age = employeeView.Age,
                    Address = employeeView.Address,
                    Salary = employeeView.Salary,
                    IsActive = employeeView.IsActive,
                    Email = employeeView.Email,
                    PhoneNumber = employeeView.PhoneNumber,
                    HiringDate = employeeView.HiringDate,
                    EmpGender = employeeView.EmpGender,
                    EmployeeTypes = employeeView.EmployeeTypes,
                    DepartmentId = employeeView.DepartmentId
                };
                var Result = _employeeService.UpdateEmployee(employeeDto);
                if (Result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }


                ModelState.AddModelError(string.Empty, "Employee Cannot Be Updated !!");

                employeeView.Departments = _departmentServices.GetAllDepartment().Select(d => new SelectListItem
                {
                    Value = d.DeptId.ToString(),
                    Text = d.Name,
                    Selected = d.DeptId == employeeView.DepartmentId
                });
                return View(employeeView);

            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    employeeView.Departments = _departmentServices.GetAllDepartment().Select(d => new SelectListItem
                    {
                        Value = d.DeptId.ToString(),
                        Text = d.Name,
                        Selected = d.DeptId == employeeView.DepartmentId
                    });
                    return View(employeeView);
                }

                else 
                { 
                _logger.LogError($"{ex.Message}");
                    return View("ErrorView", ex);
                }

            }
            
        }
        #endregion 

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool IsDeleted = _employeeService.DeleteEmployee(id);
                if (IsDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee Cannot Be Deleted !!");
                }
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    _logger.LogError($"Employee Cannot Be Updated Because: {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Employee Cannot Be Updated Because: {ex}");
                    return View("ErrorView", ex);
                }
                //Deployment
            }
            return RedirectToAction("Delete", new { id });






        }
        #endregion
    }
}
    
