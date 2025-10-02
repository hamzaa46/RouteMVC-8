using System.ComponentModel.DataAnnotations;
namespace BLL.DTOS.DepartmentDTOS.DepartmentDTOS
{
    public class CreatedDepartmentDto
    {
        [Required (ErrorMessage =" Name is needed *-*")] 
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = " Code is needed *-*")]
        [Range(100,int.MaxValue)]
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DateOfCReation { get; set; }

    }
}
