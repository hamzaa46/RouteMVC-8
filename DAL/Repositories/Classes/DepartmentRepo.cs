using DAL.Data.Contexts;
using DAL.Models.DepartmentModule;
using DAL.Repositories.Interfaces;


namespace DAL.Repositories.Classes 
{
    public class DepartmentRepo(AppDbContext dbContext):GenericRepo<Department>(dbContext) , IDepartmentRepo
    {
        private readonly AppDbContext _dbContext = dbContext;

        




    }
}
