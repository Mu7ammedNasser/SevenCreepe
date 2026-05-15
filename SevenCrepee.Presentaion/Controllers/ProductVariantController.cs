using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Constants;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Presentaion.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProductVariantController : ControllerBase
    {
        private readonly IProductVariantService _productVariantService;

        public ProductVariantController(IProductVariantService productVariantService)
        {
            _productVariantService = productVariantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _productVariantService.GetAllProductVariantsAsync();
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productVariantService.GetProductVariantByIdAsync(id);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Create(CreateProductVariantDto createProductVariantDto)
        {
            var result = await _productVariantService.CreateProductVariantAsync(createProductVariantDto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Update(int id, UpdateProductVariantDto updateProductVariantDto)
        {
            var result = await _productVariantService.UpdateProductVariantAsync(id, updateProductVariantDto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productVariantService.DeleteProductVariantAsync(id);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


    }
}
