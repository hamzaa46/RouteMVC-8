namespace DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IEmployeeRepo EmployeeRepo { get; }
        public IDepartmentRepo DepartmentRepo { get; }
        int SaveChanges();
    }
}
