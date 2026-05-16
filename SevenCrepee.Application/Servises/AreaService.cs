using Mapster;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Servises
{
    public class AreaService : IAreaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AreaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<int>> CreateAsync(CreateAreaDto createAreaDto)
        {
            var areaIsExist = await _unitOfWork.Areas.GetAsync(filter: a => a.NameAr.Equals(createAreaDto.NameAr) || a.NameEn.Equals(createAreaDto.NameEn));
            
            if(areaIsExist != null)
                return GeneralResult<int>.Failure("Area with the same name already exists (Arabic or English).");
            
            var area = createAreaDto.Adapt<Area>();

            _unitOfWork.Areas.Add(area);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<int>.Success(area.Id, "Area created successfully");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
            {
                return GeneralResult.NotFound("Area not found");
            }

            _unitOfWork.Areas.Delete(area);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.Success("Area deleted successfully");
        }

        public async Task<GeneralResult<IEnumerable<AreaDto>>> GetAllAsync()
        {
            var areas = await _unitOfWork.Areas.GetAllAsync();
            var areaDtos = areas.Adapt<IEnumerable<AreaDto>>();
            return GeneralResult<IEnumerable<AreaDto>>.Success(areaDtos);
        }

        public async Task<GeneralResult<AreaDto>> GetByIdAsync(int id)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
            {
                return GeneralResult<AreaDto>.NotFound("Area not found");
            }

            var areaDto = area.Adapt<AreaDto>();
            return GeneralResult<AreaDto>.Success(areaDto);
        }

        public async Task<GeneralResult> UpdateAsync(int id, UpdateAreaDto updateAreaDto)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
            {
                return GeneralResult.NotFound("Area not found");
            }

            var areaIsExist = await _unitOfWork.Areas.GetAsync(filter: a => (a.NameAr.Equals(updateAreaDto.NameAr) || a.NameEn.Equals(updateAreaDto.NameEn)) && a.Id != id);
           
            if(areaIsExist != null)
            {
                return GeneralResult.Failure("Area with the same name already exists (Arabic or English).");
            }


            updateAreaDto.Adapt(area);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.Success("Area updated successfully");
        }
    }
}
