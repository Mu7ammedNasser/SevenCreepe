using SevenCrepee.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface ICategoryService
    {
        Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllAsync();
        Task<GeneralResult<CategoryDto>> GetByIdAsync(int id);
        Task<GeneralResult<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<GeneralResult> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto);
        Task<GeneralResult<string>> UpdateCategoryImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host);
        Task<GeneralResult> DeleteAsync(int id);
    }
}
