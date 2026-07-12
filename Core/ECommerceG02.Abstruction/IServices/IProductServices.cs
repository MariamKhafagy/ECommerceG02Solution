using ECommerceG02.Shared.Common;
using ECommerceG02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Abstruction.IServices
{
    public interface IProductServices
    {
        Task<IEnumerable<ProductDto>> GetAllProductAsync( ProductQueryParams productQueryParams);
        Task<IEnumerable<TypeDto>>GetAllTypesAsync();
        Task<IEnumerable<BrandDto>>GetAllBrandAsync();

        Task<ProductDto>GetProductByIdAsync(int id);
    }
}
