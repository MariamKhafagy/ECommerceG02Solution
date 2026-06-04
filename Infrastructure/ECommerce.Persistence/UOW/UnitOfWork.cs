using ECommerce.Persistence.Contexts;
using ECommerce.Persistence.Repos;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Contracts.UOW;
using ECommerceG02.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.UOW
{
    public class UnitOfWork(StoreDbContext context) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _Repos = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
           
            var TypeName= typeof(TEntity).Name;

            if (_Repos.ContainsKey(TypeName))
                return (IGenericRepository<TEntity, Tkey>)_Repos[TypeName];
            else
            {
                var Repo = new GenericRepository<TEntity, Tkey>(context);
                _Repos.Add(TypeName, Repo); 
                return Repo;
            
            }

               
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
