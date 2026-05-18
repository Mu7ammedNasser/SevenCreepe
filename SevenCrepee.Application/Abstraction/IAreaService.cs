using SevenCrepee.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface IAreaService
    {
        Task<GeneralResult<IEnumerable<AreaDto>>> GetAllAsync();
        Task<GeneralResult<AreaDto>> GetByIdAsync(int id);
        Task<GeneralResult<AreaDto>> CreateAsync(CreateAreaDto createAreaDto);
        Task<GeneralResult<AreaDto>> UpdateAsync(int id, UpdateAreaDto updateAreaDto);
        Task<GeneralResult> ToggleActiveAsync(int id);
        Task<GeneralResult> DeleteAsync(int id);
    }
}
