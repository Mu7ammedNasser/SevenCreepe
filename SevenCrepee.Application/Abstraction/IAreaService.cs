using SevenCrepee.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface IAreaService
    {
        Task<GeneralResult<IEnumerable<AreaDto>>> GetAllAsync();
        Task<GeneralResult<AreaDto>> GetByIdAsync(int id);
        Task<GeneralResult<int>> CreateAsync(CreateAreaDto createAreaDto);
        Task<GeneralResult> UpdateAsync(int id, UpdateAreaDto updateAreaDto);
        Task<GeneralResult> DeleteAsync(int id);
    }
}
