using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Constants;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExtrasController : ControllerBase
    {
        private readonly IExtraService _extraService;

        public ExtrasController(IExtraService extraService)
        {
            _extraService = extraService;
        }

        // Public: active only; Admin: all
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool adminAll = false)
        {
            var result = await _extraService.GetAllAsync(adminAll);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _extraService.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateExtraDto dto)
        {
            var result = await _extraService.CreateAsync(dto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExtraDto dto)
        {
            var result = await _extraService.UpdateAsync(id, dto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("{id:int}/toggle")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _extraService.ToggleActiveAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _extraService.DeleteAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }
    }
}
