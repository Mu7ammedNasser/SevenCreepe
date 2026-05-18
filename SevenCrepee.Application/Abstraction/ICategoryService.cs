using SevenCrepee.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface ICategoryService
    {
        Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllAsync();
        Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllForAdminAsync();
        Task<GeneralResult<CategoryDto>> GetByIdAsync(int id);
        Task<GeneralResult<CategoryDto>> GetByIdForAdminAsync(int id);
        Task<GeneralResult<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<GeneralResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto);
        Task<GeneralResult> ToggleActiveAsync(int id);
        Task<GeneralResult> DeleteAsync(int id);
        Task<GeneralResult<string>> UpdateCategoryImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host);
    }
}
