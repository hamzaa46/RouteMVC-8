using AutoMapper;
using BLL.DTOS.EmployeeDTOS;
using BLL.Services.AttachementService;
using BLL.Services.Interfaces;
using DAL.Models.EmployeeModule;
using DAL.Repositories.Interfaces;

namespace BLL.Services.Classes
{
    public class EmployeeService(IUnitOfWork unitOfWork, IMapper mapper,IAttachementService attachementService) : IEmployeeService
    {
        
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IAttachementService _attachementService = attachementService;

        public IEnumerable<EmployeesDto> GetAllEmployees(bool withTracking = false)
        {
            var Employees =_unitOfWork.EmployeeRepo.GetAll(withTracking);
            //Src => Employee

            //Dest => EmployeesDto
            var EmployeesDto = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeesDto>>(Employees);

            return EmployeesDto;

        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var Employees = _unitOfWork.EmployeeRepo.GetByID(id);
            var EmployeeDetailsDto = _mapper.Map<Employee, EmployeeDetailsDto>(Employees);
            return EmployeeDetailsDto;
        }

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<CreatedEmployeeDto, Employee>(employeeDto);
            if (employeeDto.Image is not null)
            {
                employee.ImageName = _attachementService.Upload(employeeDto.Image,"Images");
            }

            _unitOfWork.EmployeeRepo.Add(employee);
            return _unitOfWork.SaveChanges();
        }

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<UpdatedEmployeeDto, Employee>(employeeDto);
            _unitOfWork.EmployeeRepo.Update(employee);
            return _unitOfWork.SaveChanges();
        }

       
        public bool DeleteEmployee(int id)
        {
            var Employee = _unitOfWork.EmployeeRepo.GetByID(id);
            if (Employee is null)
                return false;
            else
            {
                Employee.IsDeleted = true;
                _unitOfWork.EmployeeRepo.Remove(Employee);
            
                return _unitOfWork.SaveChanges() > 0 ? true : false;
            }

        }

    }
}
