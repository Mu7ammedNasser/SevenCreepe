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

        public async Task<GeneralResult<IEnumerable<CategoryDto>>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync(c => c.IsActive);
            var categoriesDto = categories.Adapt<IEnumerable<CategoryDto>>();
            return GeneralResult<IEnumerable<CategoryDto>>.Success(categoriesDto);
        }

        public async Task<GeneralResult<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetAsync(c => c.Id == id && c.IsActive);
            if (category == null)
                return GeneralResult<CategoryDto>.NotFound();

            return GeneralResult<CategoryDto>.Success(category.Adapt<CategoryDto>());
        }

        public async Task<GeneralResult<CategoryDto>> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var validationResult = await _createValidator.ValidateAsync(createCategoryDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<CategoryDto>.ValidationFailure(errors);
            }

            var isExist = await _unitOfWork.Categories.GetAsync(c => c.IsActive && (c.NameEn == createCategoryDto.NameEn || c.NameAr == createCategoryDto.NameAr));
            if (isExist != null)
                return GeneralResult<CategoryDto>.Failure("Category already exists.");

            var category = createCategoryDto.Adapt<Category>();
            _unitOfWork.Categories.Add(category);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult<CategoryDto>.Success(category.Adapt<CategoryDto>(), "Category created successfully.");

            return GeneralResult<CategoryDto>.Failure("Failed to create category.");
        }

        public async Task<GeneralResult> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateCategoryDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult.ValidationFailure(errors);
            }

            var existingCategory = await _unitOfWork.Categories.GetByIdAsync(id);
            if (existingCategory == null || !existingCategory.IsActive)
                return GeneralResult.NotFound();

            var isExist = await _unitOfWork.Categories.GetAsync(c => c.IsActive && c.Id != id && (c.NameEn == updateCategoryDto.NameEn || c.NameAr == updateCategoryDto.NameAr));
            if (isExist != null)
                return GeneralResult.Failure("Category already exists.");

            updateCategoryDto.Adapt(existingCategory);
    
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult.Success("Category updated successfully.");

            return GeneralResult.Failure("Failed to update category.");
        }

        public async Task<GeneralResult> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null || !category.IsActive)
                return GeneralResult.NotFound();

            category.IsActive = false;
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
                return GeneralResult.Success("Category deleted (deactivated) successfully.");

            return GeneralResult.Failure("Failed to delete (deactivate) category.");
        }

        public async Task<GeneralResult<string>> UpdateCategoryImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null || !category.IsActive)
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
