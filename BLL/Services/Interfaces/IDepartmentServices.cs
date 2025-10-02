using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentsDTOS;

namespace BLL.Services.Interfaces
{
    public interface IDepartmentServices
    {
        int AddDepartment(CreatedDepartmentDto departmentDto);
        IEnumerable<DepartmentDTOS> GetAllDepartment();
        DepartmentDetailsDto? GetDeptById(int id);
        bool RemoveDepartment(int id);
        int UpdateDepartment(UpdatedDepartmentDto departmentDto);
    }
}