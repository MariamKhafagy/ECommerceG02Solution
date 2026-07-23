using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Shared.Common
{
    public class PaginationResult<TEntity>
    {
        public PaginationResult(int pageIndex, int pageSiaze, int totalCount, IEnumerable<TEntity> data)
        {
            PageIndex = pageIndex;
            PageSiaze = pageSiaze;
            TotalCount = totalCount;
            Data = data;
        }

        public int PageIndex { get; set; }
        public int PageSiaze { get; set; }
        public int TotalCount { get; set; }
        public IEnumerable<TEntity> Data { get; set; }
    }
}
