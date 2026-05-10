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
        public async Task<GeneralResult<ProductVariantDto>> CreateProductVariantAsync(CreateProductVariantDto createProductVariantDto)
        {
            try
            {
                var existProduct = await _unitOfWork.Products.GetByIdAsync(createProductVariantDto.ProductId);
                if (existProduct == null)
                {
                    return GeneralResult<ProductVariantDto>.NotFound($"product with Id {createProductVariantDto.ProductId} not Exist.");
                }
                var productVariant = _mapper.Map<ProductVariant>(createProductVariantDto);
                _unitOfWork.ProductVariants.Add(productVariant);
                await _unitOfWork.SaveChangesAsync();

                var result = _mapper.Map<ProductVariantDto>(productVariant);

                return GeneralResult<ProductVariantDto>.Success(result, "Product variant created successfully.");

            }
            catch (Exception ex)
            {
                return GeneralResult<ProductVariantDto>.Failure($"Error creating product variant: {ex.Message}");
            }
        }

        public async Task<GeneralResult> DeleteProductVariantAsync(int id)
        {
            try
            {
                var productVariant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
                if (productVariant == null)
                {
                    return GeneralResult.NotFound($"Product variant with Id {id} not found.");
                }
                _unitOfWork.ProductVariants.Delete(productVariant);
                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.Success("Product variant deleted successfully.");

            }
            catch
            {
                return GeneralResult<GeneralResult>.Failure($"Error Deleting the product variant with Id {id}");
            }
        }

        public async Task<GeneralResult<IEnumerable<ProductVariantDto>>> GetAllProductVariantsAsync()
        {
            try
            {
                var productVariants = await _unitOfWork.ProductVariants.GetAllAsync();
                if (!productVariants.Any())
                {
                    return GeneralResult<IEnumerable<ProductVariantDto>>.NotFound("No product variants found.");
                }
                var resultDto = _mapper.Map<IEnumerable<ProductVariantDto>>(productVariants);

                return GeneralResult<IEnumerable<ProductVariantDto>>.Success(resultDto, "Product variants retrieved successfully.");

            }
            catch (Exception ex)
            {
                return GeneralResult<IEnumerable<ProductVariantDto>>.Failure($"Error retrieving product variants: {ex.Message}");
            }

        }


        public async Task<GeneralResult<ProductVariantDto>> GetProductVariantByIdAsync(int id)
        {
            try
            {
                var productVariant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
                if (productVariant == null)
                {
                    return GeneralResult<ProductVariantDto>.NotFound($"Product variant with Id {id} not found.");
                }
                var resultDto = _mapper.Map<ProductVariantDto>(productVariant);
                return GeneralResult<ProductVariantDto>.Success(resultDto, "Product variant retrieved successfully.");

            }
            catch (Exception ex)
            {
                return GeneralResult<ProductVariantDto>.Failure($"Error retrieving product variant: {ex.Message}");
            }
        }

        public async Task<GeneralResult<ProductVariantDto>> UpdateProductVariantAsync(int id, UpdateProductVariantDto dto)
        {
            try
            {
                var existProductVariant = await _unitOfWork.ProductVariants.GetByIdAsync(id);
                if (existProductVariant == null)
                {
                    return GeneralResult<ProductVariantDto>.NotFound($"Product variant with Id {id} not found.");
                }

                // Map the updated properties from the DTO to the existing product variant entity
                _mapper.Map(dto, existProductVariant);

                await _unitOfWork.SaveChangesAsync();
                var resultDto = _mapper.Map<ProductVariantDto>(existProductVariant);
                return GeneralResult<ProductVariantDto>.Success(resultDto, "Product variant updated successfully.");

            }
            catch (Exception ex)
            {
                return GeneralResult<ProductVariantDto>.Failure($"Error updating product variant: {ex.Message}");
            }
        }
    }
}
