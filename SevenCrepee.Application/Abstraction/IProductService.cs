using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Abstraction
{
    public interface IProductService
    {
        public Task<GeneralResult<IEnumerable<ProductDto>>> GetAllProductsAsync();
        public Task<GeneralResult<IEnumerable<ProductDto>>> GetActiveProductsAsync();
        public Task<GeneralResult<ProductDto>> GetProductByIdAsync(int id);
        public Task<GeneralResult<ProductDto>> CreateProductAsync(CreateProductDto createProductDto);
        public Task<GeneralResult<ProductDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
        public Task<GeneralResult> ToggleActiveAsync(int id);
        public Task<GeneralResult<string>> UpdateProductImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host);
        public Task<GeneralResult> DeleteProductAsync(int id);
    }
}
