using AutoMapper;
using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Exceptions;
using ECommerceG02.Domain.Models.Baskets;
using ECommerceG02.Shared.Dtos.BasketDto_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Services
{
    public class BasketServices(IBasketRepository repository ,IMapper mapper) : IBasketService
    {
        public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basket)
        {
            var CustomerBasket=mapper.Map<BasketDto,CustomerBasket>(basket);

             var SavedBasket=await repository.CreateUpdateBasketAsync(CustomerBasket);
             
             if (SavedBasket is not null)
                 return await GetBasketAsync(SavedBasket.Id);
             else
                 throw new Exception("Somthing Went Wrong at Proccess");
        }

        public async Task<bool> DeleteBasketAsync(string Key)
        {
            return await repository.DeleteBasketAsync(Key);
        }

        public async Task<BasketDto> GetBasketAsync(string Key)
        {
            var Basket=await repository.GetBasketAsync(Key);
            if (Basket is not null)
                return mapper.Map<CustomerBasket, BasketDto>(Basket);
            else
                throw new BasketNotFoundException(Key);
        }
    }
}
