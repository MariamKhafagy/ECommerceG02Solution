using ECommerceG02.Domain.Models.Products;
using ECommerceG02.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Specifications
{
    public class ProductSpecifications:BaseSpecifications<Product,int>
    {
        public ProductSpecifications(ProductQueryParams productQueryParams) : 
            base(P=>(!productQueryParams.BrandId.HasValue || P.BrandId == productQueryParams.BrandId) && (!productQueryParams.TypeId.HasValue || P.TypeId == productQueryParams.TypeId)
               && (string.IsNullOrEmpty(productQueryParams.SearchValue) || P.Name.ToLower().Contains(productQueryParams.SearchValue.ToLower())))
        {
            AddInculde(P => P.Brand);
            AddInculde(P =>P.Type);

            switch (productQueryParams.SortingOptions)
            { 
              case ProductSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
              case ProductSortingOptions.NameDesc:
                    AddOrderBy(P => P.Name);
                    break;
              case ProductSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;
              case ProductSortingOptions.PriceDesc
                    : AddOrderBy(P => P.Price);
                    break;
                default:
                    break;
                
            }

        }

        public ProductSpecifications(int id ) : base(P=>P.Id==id)
        {
            AddInculde(P => P.Brand);
            AddInculde(P => P.Type);
        }
    }
}
