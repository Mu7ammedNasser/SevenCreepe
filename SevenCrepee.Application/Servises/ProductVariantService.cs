using MapsterMapper;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Servises
{
    public class ProductVariantService : IProductVariantService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductVariantService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GeneralResult<IEnumerable<ProductVariantDto>>> GetAllProductVariantsAsync(int? productId = null)
        {
            var variants = productId.HasValue
                ? await _unitOfWork.ProductVariants.GetAllAsync(v => v.ProductId == productId.Value)
                : await _unitOfWork.ProductVariants.GetAllAsync();

            if (!variants.Any())
                return GeneralResult<IEnumerable<ProductVariantDto>>.Success(
                    Enumerable.Empty<ProductVariantDto>(), "No variants found.");

            var dtos = _mapper.Map<IEnumerable<ProductVariantDto>>(variants);
            return GeneralResult<IEnumerable<ProductVariantDto>>.Success(dtos, "Variants retrieved successfully.");
        }

        public async Task<GeneralResult<ProductVariantDto>> GetProductVariantByIdAsync(int id)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
            if (variant == null)
                return GeneralResult<ProductVariantDto>.NotFound($"Variant with ID {id} not found.");

            return GeneralResult<ProductVariantDto>.Success(
                _mapper.Map<ProductVariantDto>(variant), "Variant retrieved.");
        }

        public async Task<GeneralResult<ProductVariantDto>> CreateProductVariantAsync(CreateProductVariantDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null)
                return GeneralResult<ProductVariantDto>.NotFound($"Product with ID {dto.ProductId} not found.");

            var variant = _mapper.Map<ProductVariant>(dto);
            _unitOfWork.ProductVariants.Add(variant);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<ProductVariantDto>.Success(
                _mapper.Map<ProductVariantDto>(variant), "Variant created successfully.");
        }

        public async Task<GeneralResult<ProductVariantDto>> UpdateProductVariantAsync(int id, UpdateProductVariantDto dto)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
            if (variant == null)
                return GeneralResult<ProductVariantDto>.NotFound($"Variant with ID {id} not found.");

            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null)
                return GeneralResult<ProductVariantDto>.NotFound($"Product with ID {dto.ProductId} not found.");

            variant.NameEn = dto.NameEn;
            variant.NameAr = dto.NameAr;
            variant.DescriptionEn = dto.DescriptionEn;
            variant.DescriptionAr = dto.DescriptionAr;
            variant.Price = dto.Price;
            variant.IsActive = dto.IsActive;
            variant.ProductId = dto.ProductId;

            await _unitOfWork.SaveChangesAsync();
            return GeneralResult<ProductVariantDto>.Success(
                _mapper.Map<ProductVariantDto>(variant), "Variant updated successfully.");
        }

        public async Task<GeneralResult> ToggleActiveAsync(int id)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
            if (variant == null)
                return GeneralResult.NotFound($"Variant with ID {id} not found.");

            variant.IsActive = !variant.IsActive;
            await _unitOfWork.SaveChangesAsync();

            var status = variant.IsActive ? "activated" : "deactivated";
            return GeneralResult.Success($"Variant {status} successfully.");
        }

        public async Task<GeneralResult> DeleteProductVariantAsync(int id)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
            if (variant == null)
                return GeneralResult.NotFound($"Variant with ID {id} not found.");

            _unitOfWork.ProductVariants.Delete(variant);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Variant deleted successfully.");
        }
    }
}
