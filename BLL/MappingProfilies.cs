using AutoMapper;
using BLL.DTOS.EmployeeDTOS;
using DAL.Models.EmployeeModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MappingProfilies:Profile
    {
        public MappingProfilies()
        {
            CreateMap<Employee,EmployeesDto>().ForMember(dest=>dest.Department,options=>options.MapFrom(src=>src.Department!=null? src.Department.Name:null));
            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest => dest.EmpGender, options => options.MapFrom(Src => Src.Gender))
                .ForMember(dest => dest.EmpType, options => options.MapFrom(Src => Src.EmployeeTypes))
                .ForMember(dest => dest.Department, options => options.MapFrom(src => src.Department != null ? src.Department.Name : null))
                .ForMember(dest => dest.Image,options => options.MapFrom(src=>src.ImageName));
            CreateMap<CreatedEmployeeDto, Employee>();
            CreateMap<UpdatedEmployeeDto, Employee>();
            CreateMap<Employee, UpdatedEmployeeDto>();
           
                





        }

    }
}
