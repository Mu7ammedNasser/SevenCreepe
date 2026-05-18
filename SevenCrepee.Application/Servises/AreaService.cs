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
                return GeneralResult<AreaDto>.NotFound("Area not found");

            return GeneralResult<AreaDto>.Success(area.Adapt<AreaDto>());
        }

        public async Task<GeneralResult<AreaDto>> CreateAsync(CreateAreaDto dto)
        {
            var exists = await _unitOfWork.Areas.GetAsync(
                a => a.NameAr == dto.NameAr || a.NameEn == dto.NameEn);

            if (exists != null)
                return GeneralResult<AreaDto>.Failure("Area with the same name already exists.");

            var area = dto.Adapt<Area>();
            _unitOfWork.Areas.Add(area);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<AreaDto>.Success(area.Adapt<AreaDto>(), "Area created successfully.");
        }

        public async Task<GeneralResult<AreaDto>> UpdateAsync(int id, UpdateAreaDto dto)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
                return GeneralResult<AreaDto>.NotFound("Area not found");

            var conflict = await _unitOfWork.Areas.GetAsync(
                a => (a.NameAr == dto.NameAr || a.NameEn == dto.NameEn) && a.Id != id);
            if (conflict != null)
                return GeneralResult<AreaDto>.Failure("Area with the same name already exists.");

            area.NameAr = dto.NameAr;
            area.NameEn = dto.NameEn;
            area.ShippingPrice = dto.ShippingPrice;
            area.IsActive = dto.IsActive;

            await _unitOfWork.SaveChangesAsync();
            return GeneralResult<AreaDto>.Success(area.Adapt<AreaDto>(), "Area updated successfully.");
        }

        public async Task<GeneralResult> ToggleActiveAsync(int id)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
                return GeneralResult.NotFound("Area not found");

            area.IsActive = !area.IsActive;
            await _unitOfWork.SaveChangesAsync();

            var status = area.IsActive ? "activated" : "deactivated";
            return GeneralResult.Success($"Area {status} successfully.");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(id);
            if (area == null)
                return GeneralResult.NotFound("Area not found");

            _unitOfWork.Areas.Delete(area);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Area deleted successfully.");
        }
    }
}
