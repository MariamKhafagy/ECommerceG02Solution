using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Shared.ErrorModels
{
    public class ErrorToReturn
    {
        public int StatudCode { get; set; }
        public string Message { get; set; } = null!;
    }
}
