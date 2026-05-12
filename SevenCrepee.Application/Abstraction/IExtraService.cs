using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Abstraction
{
    public interface IExtraService
    {
        Task<GeneralResult<IEnumerable<ExtraDto>>> GetAllAsync();
        Task<GeneralResult<ExtraDto>> GetByIdAsync(int id);
        Task<GeneralResult<ExtraDto>> CreateAsync(CreateExtraDto createExtraDto);
        Task<GeneralResult> UpdateAsync(int id, UpdateExtraDto updateExtraDto);
        Task<GeneralResult> DeleteAsync(int id);
    }
}
