using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Domain.Models.Products
{
    public class ProductBrand:BaseEntity<int>
    {
        public string Name { get; set; } = null!;


    }
}
