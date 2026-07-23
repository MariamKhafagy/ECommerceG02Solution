using ECommerceG02.Domain.Contracts.Specifications;
using ECommerceG02.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Specifications
{
    public abstract class BaseSpecifications<TEntity, Tkey> : ISpecifications<TEntity, Tkey>
        where TEntity : BaseEntity<Tkey>
    {
        #region Where
        protected BaseSpecifications(Expression<Func<TEntity, bool>> _Cirteria) 
        {
            Cirteria = _Cirteria;
        }
        public Expression<Func<TEntity, bool>> Cirteria { get; private set; }
        #endregion

        #region Ordering
        public  Expression<Func<TEntity, object>> OrderBy { get; private set; }
        public  Expression<Func<TEntity, object>> OrderByDesc { get; private set; }

        protected void AddOrderBy(Expression<Func<TEntity, object>> _OrderBy)
        { 
         OrderBy=_OrderBy;
        }
        protected void AddOrderByDesc(Expression<Func<TEntity, object>> _OrderByDesc)
        {
            OrderByDesc = _OrderByDesc;
        }

        #endregion

        #region Includes
        public List<Expression<Func<TEntity, object>>> Includes { get; } = [];    
        protected void AddInculde(Expression<Func<TEntity, object>> IncludeExpression)
        {
            Includes.Add(IncludeExpression);
        }
        #endregion

        #region Pagination
        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; set; }

        public void ApplyPagination(int PageIndex, int PageSize)
        { 
          IsPaginated=true;
            Take=PageSize;
            Skip=(PageIndex - 1) * PageSize;
        
        }

        #endregion
    }
}
