using SevenCrepee.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface IProductVariantService
    {
        Task<GeneralResult<IEnumerable<ProductVariantDto>>> GetAllProductVariantsAsync();
        Task<GeneralResult<ProductVariantDto>> GetProductVariantByIdAsync(int id);
        Task<GeneralResult<ProductVariantDto>> CreateProductVariantAsync(CreateProductVariantDto createProductVariantDto);
        Task<GeneralResult<ProductVariantDto>> UpdateProductVariantAsync(int id, UpdateProductVariantDto updateProductVariantDto);
        Task<GeneralResult> DeleteProductVariantAsync(int id);
    }
}
