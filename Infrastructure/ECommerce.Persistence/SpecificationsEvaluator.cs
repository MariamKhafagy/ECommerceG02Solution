using ECommerceG02.Domain.Contracts.Specifications;
using ECommerceG02.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence
{
    public class SpecificationsEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
                      IQueryable<TEntity> BaseQuery,
                       ISpecifications<TEntity, TKey> specifications)
                       where TEntity : BaseEntity<TKey>
        {
            var Query = BaseQuery;
            //BuildQuery
            if (specifications.Cirteria is not null)
            {
                Query = Query.Where(specifications.Cirteria);
            }

            if (specifications.OrderBy is not null)
            { 
              Query=Query.OrderBy(specifications.OrderBy);
            }

            if (specifications.OrderByDesc is not null)
            { 
              Query=Query.OrderByDescending(specifications.OrderByDesc);
            }

            if (specifications.IsPaginated)
            { 
              Query=Query.Skip(specifications.Skip).Take(specifications.Take);
            }

            if (specifications.Includes is not null && specifications.Includes.Any())
            {
                Query = specifications.Includes.Aggregate(Query, (CurrnetQuery, Expression) => CurrnetQuery.Include(Expression));
            }
            return Query;
        
        }
    }
}
