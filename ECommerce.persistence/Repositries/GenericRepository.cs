using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.persistence.Repositries
{
    public class GenericRepository<TEntity, TKey> : IGenericRepositry<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;
        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;

        }
        public async Task AddAsync(TEntity entity)
        {
          await _dbContext.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);   
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()=>  await  _dbContext.Set<TEntity>().ToListAsync() ; 
      

        public async Task<TEntity?> GetByIdAsync(TKey id)=> await _dbContext.Set<TEntity>().FindAsync(id);

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);   
        }
    }
}
