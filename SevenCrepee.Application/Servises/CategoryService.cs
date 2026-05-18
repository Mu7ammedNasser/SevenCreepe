using FluentValidation;
using Mapster;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;
using System.Linq;

namespace SevenCrepee.Application.Servises
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateCategoryDto> _createValidator;
        private readonly IValidator<UpdateCategoryDto> _updateValidator;
        private readonly IFileService _fileService;

        public CategoryService(
            IUnitOfWork unitOfWork,
            IValidator<CreateCategoryDto> createValidator,
            IValidator<UpdateCategoryDto> updateValidator,
            IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _fileService = fileService;
        }

        // ─── Public: active only ────────────────────────────────────────────
        public async Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync(c => c.IsActive);
            var categoriesDto = categories.Adapt<IEnumerable<CategoryDto>>();
            return GeneralResult<IEnumerable<CategoryDto>>.Success(categoriesDto);
        }

        // ─── Admin: all categories (active + inactive) ──────────────────────
        public async Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllForAdminAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var categoriesDto = categories.Adapt<IEnumerable<CategoryDto>>();
            return GeneralResult<IEnumerable<CategoryDto>>.Success(categoriesDto);
        }

        // ─── Public: get by id (active only) ────────────────────────────────
        public async Task<GeneralResult<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetAsync(c => c.Id == id && c.IsActive);
            if (category == null)
                return GeneralResult<CategoryDto>.NotFound();

            return GeneralResult<CategoryDto>.Success(category.Adapt<CategoryDto>());
        }

        // ─── Admin: get by id (regardless of IsActive) ─────────────────────
        public async Task<GeneralResult<CategoryDto>> GetByIdForAdminAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult<CategoryDto>.NotFound();

            return GeneralResult<CategoryDto>.Success(category.Adapt<CategoryDto>());
        }

        // ─── Create ─────────────────────────────────────────────────────────
        public async Task<GeneralResult<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createCategoryDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<CategoryDto>.ValidationFailure(errors);
            }

            var isExist = await _unitOfWork.Categories.GetAsync(c => c.NameEn == createCategoryDto.NameEn || c.NameAr == createCategoryDto.NameAr);
            if (isExist != null)
                return GeneralResult<CategoryDto>.Failure("Category already exists.");

            var category = createCategoryDto.Adapt<Category>();
            _unitOfWork.Categories.Add(category);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<CategoryDto>.Success(category.Adapt<CategoryDto>(), "Category created successfully.");

            return GeneralResult<CategoryDto>.Failure("Failed to create category.");
        }

        // ─── Update (admin — works for both active & inactive categories) ───
        public async Task<GeneralResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateCategoryDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<CategoryDto>.ValidationFailure(errors);
            }

            var existingCategory = await _unitOfWork.Categories.GetByIdAsync(id);
            if (existingCategory == null)
                return GeneralResult<CategoryDto>.NotFound();

            // Check for duplicate names (excluding the current category)
            var isExist = await _unitOfWork.Categories.GetAsync(c =>
                c.Id != id && (c.NameEn == updateCategoryDto.NameEn || c.NameAr == updateCategoryDto.NameAr));
            if (isExist != null)
                return GeneralResult<CategoryDto>.Failure("Category already exists.");

            // Preserve the existing ImageUrl if the update DTO sends null/empty
            var preservedImageUrl = existingCategory.ImageUrl;

            existingCategory.NameEn = updateCategoryDto.NameEn;
            existingCategory.NameAr = updateCategoryDto.NameAr;
            existingCategory.DescriptionEn = updateCategoryDto.DescriptionEn;
            existingCategory.DescriptionAr = updateCategoryDto.DescriptionAr;
            existingCategory.IsActive = updateCategoryDto.IsActive;

            // Only overwrite ImageUrl if a new one is explicitly provided
            if (!string.IsNullOrWhiteSpace(updateCategoryDto.ImageUrl))
            {
                existingCategory.ImageUrl = updateCategoryDto.ImageUrl;
            }
            // If imageUrl is explicitly "" (empty), the admin wants to clear it
            // If imageUrl is null, preserve the existing one
            else if (updateCategoryDto.ImageUrl == "")
            {
                existingCategory.ImageUrl = null;
            }
            // else: keep preservedImageUrl (already in entity, no change needed)

            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<CategoryDto>.Success(existingCategory.Adapt<CategoryDto>(), "Category updated successfully.");

            // If nothing changed in DB (same values), still return success with current data
            return GeneralResult<CategoryDto>.Success(existingCategory.Adapt<CategoryDto>(), "No changes detected.");
        }

        // ─── Toggle Active/Inactive ─────────────────────────────────────────
        public async Task<GeneralResult> ToggleActiveAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult.NotFound();

            category.IsActive = !category.IsActive;
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
            {
                var status = category.IsActive ? "activated" : "deactivated";
                return GeneralResult.Success($"Category {status} successfully.");
            }

            return GeneralResult.Failure("Failed to toggle category status.");
        }

        // ─── Hard Delete ────────────────────────────────────────────────────
        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult.NotFound();

            _unitOfWork.Categories.Delete(category);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult.Success("Category deleted successfully.");

            return GeneralResult.Failure("Failed to delete category.");
        }

        // ─── Upload Image ───────────────────────────────────────────────────
        public async Task<GeneralResult<string>> UpdateCategoryImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return GeneralResult<string>.NotFound("Category not found");

            var result = await _fileService.UploadFileAsync(request, baseUrl, schema, host);

            if (result.IsSuccess)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(category.ImageUrl))
                {
                    _fileService.DeleteFile(category.ImageUrl, baseUrl);
                }

                category.ImageUrl = result.Data;
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }
    }
}
