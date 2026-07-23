using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Shared.Common;
using ECommerceG02.Shared.Dtos;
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
    public class ProductController(IServiceManager serviceManager):ControllerBase
    {
        //GetAllProducts
        //Get BaseUrl/api/Product
        [HttpGet]
        public async Task<ActionResult<PaginationResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams productQueryParams)
        {
            var Products = await serviceManager.ProductServices.GetAllProductAsync(productQueryParams);

            return Ok(Products); //statue Code 200
        }

        [HttpGet("Brands")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        {
            var Brands = await serviceManager.ProductServices.GetAllBrandAsync();

            return Ok(Brands); //statue Code 200
        }

        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var Types = await serviceManager.ProductServices.GetAllTypesAsync();

            return Ok(Types); //statue Code 200
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await serviceManager.ProductServices.GetProductByIdAsync(id);

            return Ok(product); //statue Code 200
        }


    }
}
