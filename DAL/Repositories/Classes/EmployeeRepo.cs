using DAL.Data.Contexts;
using DAL.Models.EmployeeModule;
using DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Classes
{
    public class EmployeeRepo(AppDbContext dbContext) : GenericRepo<Employee>(dbContext) , IEmployeeRepo
    {
        private readonly AppDbContext _dbContext = dbContext;

       
    }
}
