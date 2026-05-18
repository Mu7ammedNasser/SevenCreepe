using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SevenCrepee.Application;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Constants;
using SevenCrepee.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SevenCrepee.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _env;

        public CategoryController(ICategoryService categoryService, IWebHostEnvironment env)
        {
            _categoryService = categoryService;
            _env = env;
        }

        // Public: active only
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoryService.GetAllAsync();
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        // Admin: all categories (active + inactive)
        [HttpGet("admin")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> GetAllForAdmin()
        {
            var result = await _categoryService.GetAllForAdminAsync();
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        // Public: get by ID (active only)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var result = await _categoryService.GetByIdAsync(id);
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        // Admin: create category
        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto createCategoryDto)
        {
            var result = await _categoryService.CreateAsync(createCategoryDto);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        // Admin: update category
        [HttpPut("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            var result = await _categoryService.UpdateAsync(id, updateCategoryDto);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        // Admin: toggle active/inactive (switch behavior)
        [HttpPatch("{id:int}/toggle")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> ToggleActive([FromRoute] int id)
        {
            var result = await _categoryService.ToggleActiveAsync(id);
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        // Admin: hard delete
        [HttpDelete("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await _categoryService.DeleteAsync(id);
            if (!result.IsSuccess) return NotFound(result);
            return Ok(result);
        }

        // Admin: upload category image
        [HttpPost("{id:int}/image")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> UpdateImage(int id, [FromForm] UploadFileRequest request)
        {
            var schema = Request.Scheme;
            var host = Request.Host.Value;
            var baseUrl = _env.WebRootPath;

            var result = await _categoryService.UpdateCategoryImageAsync(id, request, baseUrl, schema, host);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
