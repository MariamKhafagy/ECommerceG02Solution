using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Domain.Contracts.UOW
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity,Tkey> GetRepository<TEntity,Tkey>()
             where TEntity:BaseEntity<Tkey>;
        Task<int> SaveChangesAsync();

    }
}
