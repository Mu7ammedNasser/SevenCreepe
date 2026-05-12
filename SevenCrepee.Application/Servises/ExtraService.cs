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

        public async Task<GeneralResult<IEnumerable<ExtraDto>>> GetAllAsync()
        {
            var extras = await _unitOfWork.Extras.GetAllAsync(e => e.IsActive);
            var extrasDto = extras.Adapt<IEnumerable<ExtraDto>>();
            return GeneralResult<IEnumerable<ExtraDto>>.Success(extrasDto);
        }

        public async Task<GeneralResult<ExtraDto>> GetByIdAsync(int id)
        {
            var extra = await _unitOfWork.Extras.GetAsync(e => e.Id == id && e.IsActive);
            if (extra == null)
                return GeneralResult<ExtraDto>.NotFound();

            return GeneralResult<ExtraDto>.Success(extra.Adapt<ExtraDto>());
        }

        public async Task<GeneralResult<ExtraDto>> CreateAsync(CreateExtraDto createExtraDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createExtraDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<ExtraDto>.ValidationFailure(errors);
            }

            var isExist = await _unitOfWork.Extras.GetAsync(e =>
                e.IsActive && (e.NameEn == createExtraDto.NameEn || e.NameAr == createExtraDto.NameAr));
            if (isExist != null)
                return GeneralResult<ExtraDto>.Failure("Extra already exists.");

            var extra = createExtraDto.Adapt<Extra>();
            extra.IsActive = true;

            _unitOfWork.Extras.Add(extra);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<ExtraDto>.Success(extra.Adapt<ExtraDto>(), "Extra created successfully.");

            return GeneralResult<ExtraDto>.Failure("Failed to create extra.");
        }

        public async Task<GeneralResult> UpdateAsync(int id, UpdateExtraDto updateExtraDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateExtraDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult.ValidationFailure(errors);
            }

            var existingExtra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (existingExtra == null || !existingExtra.IsActive)
                return GeneralResult.NotFound();

            var isExist = await _unitOfWork.Extras.GetAsync(e =>
                e.IsActive && e.Id != id && (e.NameEn == updateExtraDto.NameEn || e.NameAr == updateExtraDto.NameAr));
            if (isExist != null)
                return GeneralResult.Failure("Extra already exists.");

            updateExtraDto.Adapt(existingExtra);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult.Success("Extra updated successfully.");

            return GeneralResult.Failure("Failed to update extra.");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null || !extra.IsActive)
                return GeneralResult.NotFound();

            extra.IsActive = false;
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult.Success("Extra deleted (deactivated) successfully.");

            return GeneralResult.Failure("Failed to delete (deactivate) extra.");
        }
    }
}
