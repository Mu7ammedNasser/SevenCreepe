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
        private readonly IProductVariantService _variantService;

        public ProductVariantController(IProductVariantService variantService)
        {
            _variantService = variantService;
        }

        // Optional: filter by productId via query string ?productId=5
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? productId = null)
        {
            var result = await _variantService.GetAllProductVariantsAsync(productId);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _variantService.GetProductVariantByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateProductVariantDto dto)
        {
            var result = await _variantService.CreateProductVariantAsync(dto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductVariantDto dto)
        {
            var result = await _variantService.UpdateProductVariantAsync(id, dto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("{id:int}/toggle")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _variantService.ToggleActiveAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _variantService.DeleteProductVariantAsync(id);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
