using AutoMapper;
using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Contracts.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Services
{
    public class ServiceManager(IMapper mapper,IUnitOfWork unitOfWork) : IServiceManager
    {
        private readonly Lazy<IProductServices> LazyProductServices = new Lazy<IProductServices>(() => new ProductServices(unitOfWork, mapper));
        public IProductServices ProductServices => LazyProductServices.Value;
    }
}
