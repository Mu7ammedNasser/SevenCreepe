using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Abstraction
{
    public interface IProductVariantService
    {
        Task<GeneralResult<IEnumerable<ProductVariantDto>>> GetAllProductVariantsAsync(int? productId = null);
        Task<GeneralResult<ProductVariantDto>> GetProductVariantByIdAsync(int id);
        Task<GeneralResult<ProductVariantDto>> CreateProductVariantAsync(CreateProductVariantDto createProductVariantDto);
        Task<GeneralResult<ProductVariantDto>> UpdateProductVariantAsync(int id, UpdateProductVariantDto updateProductVariantDto);
        Task<GeneralResult> ToggleActiveAsync(int id);
        Task<GeneralResult> DeleteProductVariantAsync(int id);
    }
}
