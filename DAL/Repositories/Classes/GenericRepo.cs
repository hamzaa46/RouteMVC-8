using DAL.Data.Contexts;
using DAL.Repositories.Interfaces;

namespace DAL.Repositories.Classes
{
    public class GenericRepo<TEntity>(AppDbContext dbContext):IGenericRepo<TEntity> where TEntity : Base
    {
        private readonly AppDbContext _dbContext = dbContext;


        // get all
        public IEnumerable<TEntity> GetAll(bool WithTracking = false)
        {
            if (WithTracking)
            {
                return _dbContext.Set<TEntity>().ToList();
            }
            else
            {
                return _dbContext.Set<TEntity>().AsNoTracking().ToList();
            }
        }

        // get by id


        public TEntity? GetByID(int id)=> _dbContext.Set<TEntity>().Find(id);
            
        
        //add

        public void Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add( entity);
           
        }

        //update 
        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            
        }

        //delete

        public void Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            

        }

       
    }
}
