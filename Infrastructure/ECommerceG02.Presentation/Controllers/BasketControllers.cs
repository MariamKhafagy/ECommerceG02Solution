using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Shared.Dtos.BasketDto_s;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket(string key)
        {
            var Basket = await serviceManager.BasketServices.GetBasketAsync(key);
            return Ok(Basket);

        }
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateUpdateBasket(BasketDto basket)
        { 
          var InternalBasket=await serviceManager.BasketServices.CreateOrUpdateBasketAsync(basket);
            return Ok(InternalBasket);
        
        }
        [HttpDelete("{key}")]
        public async Task<ActionResult<bool>> DeleteBasket(string key)
        { 
         var Result=await serviceManager.BasketServices.DeleteBasketAsync(key);
            return Ok(Result);
        
        }



    }
}
