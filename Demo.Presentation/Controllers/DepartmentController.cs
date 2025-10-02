using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentsDTOS;
using BLL.Services.Interfaces;
using BLL.ViewModels.DepartmentVeiwModel;
using Microsoft.AspNetCore.Mvc;



namespace BLL.Controllers
{
    public class DepartmentController(IDepartmentServices departmentServices,ILogger<DepartmentController> logger,IWebHostEnvironment Env) : Controller
    {
        private readonly IDepartmentServices _departmentServices = departmentServices;
        private readonly ILogger<DepartmentController> _logger = logger;
        private readonly IWebHostEnvironment _Env = Env;


        public IActionResult Index()
        {
            var Department= _departmentServices.GetAllDepartment();
            return View(Department);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentVeiwModel veiwModel)
        {
            if (ModelState.IsValid)
            {

                //return View(Dept);
                try
                {
                    var departmentDto = new CreatedDepartmentDto()
                    {
                        Code = veiwModel.Code,
                        Name = veiwModel.Name,
                        Description = veiwModel.Description,
                        DateOfCReation = veiwModel.DateOfCReation
                    };

                    int Dept = _departmentServices.AddDepartment(departmentDto);
                    string Message;
                    if (Dept > 0) 
                    {
                        Message = $"Department : {veiwModel.Name} Created Successfully";
                    }
                    else
                    {
                        Message = $"Department : {veiwModel.Name} Cannot Be Created !";
                    }
                    TempData["Message"] = Message;
                    return RedirectToAction(nameof(Index));


                }
                catch (Exception ex)
                {
                    //Development
                    if (_Env.IsDevelopment())
                    {
                        _logger.LogError($"Department Cannot Be Created Because: {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department Cannot Be Created Because: {ex}");
                        return View("ErrorView");
                    }
                    //Deployment
                }

            }
            return View(veiwModel);

        }
        #endregion

        #region Details
        public IActionResult Details (int? id) 
        {
            if (!id.HasValue) return BadRequest();

            var Department = _departmentServices.GetDeptById(id.Value);
            if(Department is null) return NotFound();
            return View(Department);  
        
        }
        #endregion

        #region Edit 
        [HttpGet]

        public ActionResult Edit(int? id) 
        {
            if (!id.HasValue) return BadRequest();

            var Department = _departmentServices.GetDeptById(id.Value);
            if (Department is null) return NotFound();
            var DepartmentViewModel = new DepartmentVeiwModel()
            {
                Code = Department.Code,
                Name = Department.Name,
                Description = Department.Description,
                DateOfCReation = Department.DateOfCReation,

            };
            return View(DepartmentViewModel);
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int? id, DepartmentVeiwModel updatedDepartmentVM)
        {
            if (ModelState.IsValid)
            {

                //return View(Dept);
                try
                {
                    if (!id.HasValue) return BadRequest();
                    var UpdatedDeptDto = new UpdatedDepartmentDto()
                    {
                        Id = id.Value,
                        Code = updatedDepartmentVM.Code,
                        Name = updatedDepartmentVM.Name,
                        Description = updatedDepartmentVM.Description,
                        DateOfCReation = updatedDepartmentVM.DateOfCReation
                    };
                    int Dept = _departmentServices.UpdateDepartment(UpdatedDeptDto);
                    if (Dept > 0)
                    {
                        //return View("Index",_departmentService.GetAllDepts());
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Cannot Be Updated !");
                    }

                }
                catch (Exception ex)
                {
                    //Development
                    if (_Env.IsDevelopment())
                    {
                        _logger.LogError($"Department Cannot Be Updated Because: {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Department Cannot Be Updated Because: {ex}");
                        return View("ErrorView", ex);

                    }
                    //Deployment
                }

            }
            return View(updatedDepartmentVM);

        }

        #endregion

        #region Delete
        //[HttpGet]

        //public IActionResult Delete(int? id)
        //{
        //    if (!id.HasValue)return BadRequest();//400 
        //    var Dept = _departmentService.GetDeptById(id.Value);
        //    if (Dept is null) return NotFound();
        //    return View(Dept);
        ///}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id) 
        {
            if (id == 0) return BadRequest();
            try
            {
                bool IsDeleted = _departmentServices.RemoveDepartment(id);
                if (IsDeleted)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Department Cannot Be Deleted !!");
                }
            }
            catch (Exception ex)
            {
                if (_Env.IsDevelopment())
                {
                    _logger.LogError($"Department Cannot Be Updated Because: {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Department Cannot Be Updated Because: {ex}");
                    return View("ErrorView", ex);
                }
                //Deployment
            }
            return RedirectToAction("Delete", new { id });
        }

        #endregion



    }
}
