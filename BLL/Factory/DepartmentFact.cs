using BLL.DTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentsDTOS;
using DAL.Models.DepartmentModule;

namespace BLL.Factory
{
    public static class DepartmentFact
    {
        public static DepartmentDTOS ToDepartmentDto(this Department D)
        {
            return new DepartmentDTOS
            {
                DeptId = D.Id,
                Code = D.Code,
                Name = D.Name,
                Description = D.Description!,
                DateOfCReation = D.CreatedOn

            };
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department Dept)
        {
            return new DepartmentDetailsDto
            {
                DeptId = Dept.Id,
                Name = Dept.Name,
                Code = Dept.Code,
                Description = Dept.Description,
                DateOfCReation = Dept.CreatedOn,
                ModifiedBy = Dept.ModifiedBy,
                ModifiedOn = Dept.ModifiedOn,
                IsDeleted = Dept.IsDeleted,

            };
        }

        public static Department ToEntity(this CreatedDepartmentDto departmentDto)
        {
            return new Department()
            {
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                CreatedOn = departmentDto.DateOfCReation

            };
        }
        public static Department ToEntity(this UpdatedDepartmentDto departmentDto)
        {
            return new Department()
            {
                Id = departmentDto.Id,
                Description = departmentDto.Description,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                CreatedOn = departmentDto.DateOfCReation

            };
        }
    }
}
