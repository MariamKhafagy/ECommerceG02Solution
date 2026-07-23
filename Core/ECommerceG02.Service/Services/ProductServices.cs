using AutoMapper;
using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Contracts.UOW;
using ECommerceG02.Domain.Exceptions;
using ECommerceG02.Domain.Models.Products;
using ECommerceG02.Service.Specifications;
using ECommerceG02.Shared.Common;
using ECommerceG02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Services
{
    public class ProductServices(IUnitOfWork unitOfWork,IMapper mapper) : IProductServices
    {
        public async Task<IEnumerable<BrandDto>> GetAllBrandAsync()
        {
            var Repo = unitOfWork.GetRepository<ProductBrand, int>();

            var Brands = await Repo.GetAllAsync();

            var BrandDto = mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandDto>>(Brands);
            return BrandDto;
        }

        public async Task<PaginationResult<ProductDto>> GetAllProductAsync(ProductQueryParams queryParams)
        {
            var Spec = new ProductSpecifications(queryParams); //WHere null 
            var Products= await unitOfWork.GetRepository<Product, int>().GetAllWithSpecificationsAsync(Spec);

            var Data= mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(Products);
            var Size=Data.Count();
            //Total Count

            var CountSpec = new CountProductSpecifications(queryParams);
            var Count = await unitOfWork.GetRepository<Product, int>().GetCountWithSpecificationsAsync(CountSpec);
            return new PaginationResult<ProductDto>(queryParams.PageIndex, Size, Count, Data);
           
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();

            return mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDto>>(Types);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var Spec = new ProductSpecifications(id);
            var Product=await unitOfWork.GetRepository<Product,int>().GetByIdWithSpecificationsAsync(Spec);

            if (Product is null)
            {
                throw new ProductNotFound(id);
            }

            return mapper.Map<Product, ProductDto>(Product);
        }
    }
}
