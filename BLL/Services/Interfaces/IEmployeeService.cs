using BLL.DTOS.EmployeeDTOS;

namespace BLL.Services.Interfaces
{
    public interface IEmployeeService
    {
        IEnumerable<EmployeesDto>GetAllEmployees(bool withTracking);
        EmployeeDetailsDto? GetEmployeeById(int id);
        int CreateEmployee(CreatedEmployeeDto employeeDto);
        int UpdateEmployee(UpdatedEmployeeDto employeeDto);
        bool DeleteEmployee(int id);
    }
}
