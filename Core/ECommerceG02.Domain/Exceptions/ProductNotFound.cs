using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Domain.Exceptions
{
    public  sealed class ProductNotFound(int id):NotFoundException($"Product With Id {id} is Not Found")
    {
    }
}
