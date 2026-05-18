using FluentValidation;
using Mapster;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Servises
{
    public class ExtraService : IExtraService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateExtraDto> _createValidator;
        private readonly IValidator<UpdateExtraDto> _updateValidator;

        public ExtraService(
            IUnitOfWork unitOfWork,
            IValidator<CreateExtraDto> createValidator,
            IValidator<UpdateExtraDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // adminAll = true → returns ALL extras (active + inactive) for admin panel
        public async Task<GeneralResult<IEnumerable<ExtraDto>>> GetAllAsync(bool adminAll = false)
        {
            var extras = adminAll
                ? await _unitOfWork.Extras.GetAllAsync()
                : await _unitOfWork.Extras.GetAllAsync(e => e.IsActive);

            var extrasDto = extras.Adapt<IEnumerable<ExtraDto>>();
            return GeneralResult<IEnumerable<ExtraDto>>.Success(extrasDto);
        }

        public async Task<GeneralResult<ExtraDto>> GetByIdAsync(int id)
        {
            var extra = await _unitOfWork.Extras.GetAsync(e => e.Id == id);
            if (extra == null)
                return GeneralResult<ExtraDto>.NotFound();

            return GeneralResult<ExtraDto>.Success(extra.Adapt<ExtraDto>());
        }

        public async Task<GeneralResult<ExtraDto>> CreateAsync(CreateExtraDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<ExtraDto>.ValidationFailure(errors);
            }

            var isExist = await _unitOfWork.Extras.GetAsync(e =>
                e.NameEn == dto.NameEn || e.NameAr == dto.NameAr);
            if (isExist != null)
                return GeneralResult<ExtraDto>.Failure("Extra with same name already exists.");

            var extra = dto.Adapt<Extra>();
            extra.IsActive = true;

            _unitOfWork.Extras.Add(extra);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<ExtraDto>.Success(extra.Adapt<ExtraDto>(), "Extra created successfully.");
        }

        public async Task<GeneralResult<ExtraDto>> UpdateAsync(int id, UpdateExtraDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<ExtraDto>.ValidationFailure(errors);
            }

            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return GeneralResult<ExtraDto>.NotFound();

            var conflict = await _unitOfWork.Extras.GetAsync(e =>
                e.Id != id && (e.NameEn == dto.NameEn || e.NameAr == dto.NameAr));
            if (conflict != null)
                return GeneralResult<ExtraDto>.Failure("Extra with same name already exists.");

            extra.NameEn = dto.NameEn;
            extra.NameAr = dto.NameAr;
            extra.DescriptionEn = dto.DescriptionEn;
            extra.DescriptionAr = dto.DescriptionAr;
            extra.Price = dto.Price;

            await _unitOfWork.SaveChangesAsync();
            return GeneralResult<ExtraDto>.Success(extra.Adapt<ExtraDto>(), "Extra updated successfully.");
        }

        public async Task<GeneralResult> ToggleActiveAsync(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return GeneralResult.NotFound();

            extra.IsActive = !extra.IsActive;
            await _unitOfWork.SaveChangesAsync();

            var status = extra.IsActive ? "activated" : "deactivated";
            return GeneralResult.Success($"Extra {status} successfully.");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return GeneralResult.NotFound();

            _unitOfWork.Extras.Delete(extra);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Extra deleted successfully.");
        }
    }
}
