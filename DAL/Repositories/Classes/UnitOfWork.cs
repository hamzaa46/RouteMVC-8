using DAL.Data.Contexts;
using DAL.Repositories.Interfaces;

namespace DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Lazy<IEmployeeRepo> _employeeRepo;
        private readonly Lazy<IDepartmentRepo> _departmentRepo;
        private readonly AppDbContext _dbContext;
        public UnitOfWork(IEmployeeRepo employeeRepo,IDepartmentRepo departmentRepo,AppDbContext dbContext) 
        {
            _departmentRepo = new Lazy<IDepartmentRepo>(() => new DepartmentRepo(_dbContext));
            _employeeRepo = new Lazy<IEmployeeRepo>(() => new EmployeeRepo(_dbContext));
            _dbContext = dbContext;

        }
        public IEmployeeRepo EmployeeRepo => _employeeRepo.Value;

        public IDepartmentRepo DepartmentRepo =>_departmentRepo.Value;

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}
