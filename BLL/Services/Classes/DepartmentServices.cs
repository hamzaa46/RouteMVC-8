using BLL.DTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentsDTOS;
using BLL.Factory;
using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;


namespace BLL.Services.Classes
{
    public class DepartmentServices(IUnitOfWork unitOfWork) : IDepartmentServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public IEnumerable<DepartmentDTOS> GetAllDepartment()
        {
            var Dept = _unitOfWork.DepartmentRepo. GetAll();
            return Dept.Select(d => d.ToDepartmentDto());



        }


        public DepartmentDetailsDto? GetDeptById(int id)
        {
            var Dept = _unitOfWork.DepartmentRepo.GetByID(id);
            if (Dept is null) return null;
            //Mapping [Manula Mapping]
            return Dept.ToDepartmentDetailsDto();



        }

        public int AddDepartment(CreatedDepartmentDto departmentDto)
        {
            var dpt = departmentDto.ToEntity();
            _unitOfWork.DepartmentRepo.Add(dpt);
            return _unitOfWork.SaveChanges();
        }


        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            _unitOfWork.DepartmentRepo.Update(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }


        public bool RemoveDepartment(int id)
        {
            var dpp = _unitOfWork.DepartmentRepo.GetByID(id);
            if (dpp is null) return false;
            else
            {
                _unitOfWork.DepartmentRepo.Remove(dpp);
                return _unitOfWork.SaveChanges() > 0 ? true : false;
            }
        }








    }
}
