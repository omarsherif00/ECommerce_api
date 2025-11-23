    using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.persistence.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private readonly Dictionary<Type, object> _repositories = [];  
        public UnitOfWork(StoreDbContext dbContext) {
        
            _dbContext = dbContext;
        }
        public IGenericRepositry<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var entityType= typeof(TEntity);
            if (_repositories.TryGetValue(entityType, out var repository)) {

                return (IGenericRepositry<TEntity, TKey>)repository;
            }
            var newRepo = new GenericRepository<TEntity, TKey>(_dbContext);
            _repositories[entityType] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync()=> await _dbContext.SaveChangesAsync();    
    }
}
