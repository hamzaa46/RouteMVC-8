using DAL.Models.EmployeeModule;

namespace DAL.Models.DepartmentModule
{
    public class Department:Base
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    }
}
