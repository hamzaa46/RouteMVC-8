using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS.DepartmentDTOS.DepartmentDTOS
{
    public class DepartmentDetailsDto
    {
        public int DeptId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DateOfCReation { get; set; }
        public int ModifiedBy { get; set; }//User id
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } // Soft delete  

    }
}
