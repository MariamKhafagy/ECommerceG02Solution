using ECommerceG02.Domain.Contracts.Specifications;
using ECommerceG02.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Domain.Contracts.Repos
{
    public interface IGenericRepository<TEntity,Tkey>where TEntity : BaseEntity<Tkey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync();//Async
        Task<TEntity> GetByIdAsync(Tkey id);//Async
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);

        Task<IEnumerable<TEntity>> GetAllWithSpecificationsAsync(ISpecifications<TEntity,Tkey> specifications); //Async
        Task<TEntity> GetByIdWithSpecificationsAsync(ISpecifications<TEntity, Tkey> specifications);//Async

        Task<int> GetCountWithSpecificationsAsync(ISpecifications<TEntity, Tkey> specifications); 

    }
}
