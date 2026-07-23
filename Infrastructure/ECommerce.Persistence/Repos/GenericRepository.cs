using ECommerce.Persistence.Contexts;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Contracts.Specifications;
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

        public async Task<IEnumerable<TEntity>> GetAllWithSpecificationsAsync(ISpecifications<TEntity, Tkey> specifications)
        {
            var Query = SpecificationsEvaluator.CreateQuery(context.Set<TEntity>(), specifications);

            return await Query.ToListAsync();
        }

        public async Task<TEntity> GetByIdWithSpecificationsAsync(ISpecifications<TEntity, Tkey> specifications)
        {
            var Query = SpecificationsEvaluator.CreateQuery(context.Set<TEntity>(), specifications);
            return await  Query.FirstOrDefaultAsync();
        }

        public async Task<int> GetCountWithSpecificationsAsync(ISpecifications<TEntity, Tkey> specifications)
        {
            var Query = SpecificationsEvaluator.CreateQuery(context.Set<TEntity>(), specifications);

            return await Query.CountAsync();
        }
    }
}
