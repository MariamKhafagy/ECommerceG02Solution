using AutoMapper;
using ECommerceG02.Domain.Models.Products;
using ECommerceG02.Shared.Dtos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.MappingProfiles
{
    public class PictureUrlResolver(IConfiguration configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty;
            else
            { 
                var Url= $"{configuration.GetSection("Urls")["BaseURL"]}{source.PictureUrl}";
                return Url ;
            
            }
               
        }
    }
}
