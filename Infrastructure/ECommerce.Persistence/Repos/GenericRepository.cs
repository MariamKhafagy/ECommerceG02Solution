using ECommerce.Persistence.Contexts;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repos
{
    public class GenericRepository<TEntity, Tkey>(StoreDbContext context) : IGenericRepository<TEntity, Tkey>
        where TEntity : BaseEntity<Tkey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync() => await context.Set<TEntity>().ToListAsync();

        public async Task<TEntity> GetByIdAsync(Tkey id) => await context.Set<TEntity>().FindAsync(id);
      
        public void Add(TEntity entity)=>context.Set<TEntity>().Add(entity);
        
        public void Update(TEntity entity) => context.Set<TEntity>().Update(entity);


        public void Delete(TEntity entity) => context.Set<TEntity>().Remove(entity);




    }
}
