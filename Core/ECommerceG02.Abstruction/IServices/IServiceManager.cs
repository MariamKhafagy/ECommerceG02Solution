using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Abstruction.IServices
{
    public interface IServiceManager
    {
        public IProductServices ProductServices { get; } //set servicew Manager
        public IBasketService BasketServices { get; }
    }
}
