using AutoMapper;
using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Contracts.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Services
{
    public class ServiceManager(IUnitOfWork unitOfWork, IMapper mapper,IBasketRepository basketRepository) : IServiceManager
    {
        private readonly Lazy<IProductServices> LazyProductServices = new Lazy<IProductServices>(() => new ProductServices(unitOfWork, mapper));
        public IProductServices ProductServices => LazyProductServices.Value; //Generate Object

        private readonly Lazy<IBasketService> LazyBasketServices = new Lazy<IBasketService>(() =>  new BasketServices(basketRepository,mapper));
        public IBasketService BasketServices => LazyBasketServices.Value;

    }
}
