using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Abstraction
{
    public interface IExtraService
    {
        Task<GeneralResult<IEnumerable<ExtraDto>>> GetAllAsync(bool adminAll = false);
        Task<GeneralResult<ExtraDto>> GetByIdAsync(int id);
        Task<GeneralResult<ExtraDto>> CreateAsync(CreateExtraDto createExtraDto);
        Task<GeneralResult<ExtraDto>> UpdateAsync(int id, UpdateExtraDto updateExtraDto);
        Task<GeneralResult> ToggleActiveAsync(int id);
        Task<GeneralResult> DeleteAsync(int id);
    }
}
