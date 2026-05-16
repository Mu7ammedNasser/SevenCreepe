using MapsterMapper;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Servises
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<GeneralResult<IEnumerable<ProductDto>>> GetAllProductsAsync()
        {

            var products = await _unitOfWork.Products.GetAllAsync(
                null,
                null,
                false,
                false,
                p => p.Category,
                p => p.Variants
            );
            if (products == null || !products.Any())
            {
                return GeneralResult<IEnumerable<ProductDto>>.Success(Enumerable.Empty<ProductDto>(),
                                                               "No products found.");
            }

            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            return GeneralResult<IEnumerable<ProductDto>>.Success(productsDto, "Products retrieved successfully.");

        }

        public async Task<GeneralResult<IEnumerable<ProductDto>>> GetActiveProductsAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync(
                p => p.IsActive, // filter active products
                null,
                false,
                false,
                p => p.Category,
                p => p.Variants
            );
            if (products == null || !products.Any())
            {
                return GeneralResult<IEnumerable<ProductDto>>.Success(Enumerable.Empty<ProductDto>(),
                                                               "No active products found.");
            }

            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            return GeneralResult<IEnumerable<ProductDto>>.Success(productsDto, "Active products retrieved successfully.");


        }

        public async Task<GeneralResult<ProductDto>> GetProductByIdAsync(int id)
        {

            var product = await _unitOfWork.Products.GetAsync(

                p => p.Id == id,
                false,
                p => p.Category,
                p => p.Variants
                );
            if (product == null)
            {
                return GeneralResult<ProductDto>.NotFound($"Product with ID {id} not found.");
            }
            var productDto = _mapper.Map<ProductDto>(product);
            return GeneralResult<ProductDto>.Success(productDto, "Product retrieved successfully.");
        }
        public async Task<GeneralResult<ProductDto>> CreateProductAsync(CreateProductDto createProductDto)
        {

            var categoryExists = await _unitOfWork.Categories.GetAsync(c => c.Id == createProductDto.CategoryId);
            if (categoryExists == null)
            {
                return GeneralResult<ProductDto>.NotFound($"Category with ID {createProductDto.CategoryId} not found.");
            }

            var product = _mapper.Map<Product>(createProductDto);

            _unitOfWork.Products.Add(product);
            await _unitOfWork.SaveChangesAsync();
            var productDto = _mapper.Map<ProductDto>(product);
            return GeneralResult<ProductDto>.Success(productDto, "Product created successfully.");


        }

        public async Task<GeneralResult> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetAsync(p => p.Id == id);
            if (product == null)
            {
                return GeneralResult.NotFound($"Product with ID {id} not found.");
            }
            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Product deleted successfully.");


        }
        public async Task<GeneralResult<ProductDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {

            var product = await _unitOfWork.Products.GetAsync(p => p.Id == id);
            if (product == null)
            {
                return GeneralResult<ProductDto>.NotFound($"Product with ID {id} not found.");
            }
            var categoryExists = await _unitOfWork.Categories.GetAsync(c => c.Id == updateProductDto.CategoryId);

            if (categoryExists == null)
            {
                return GeneralResult<ProductDto>.NotFound($"Category with ID {updateProductDto.CategoryId} not found.");
            }

            // Map the updated fields from the DTO to the existing product entity
            _mapper.Map(updateProductDto, product);

            await _unitOfWork.SaveChangesAsync();
            var productDto = _mapper.Map<ProductDto>(product);
            return GeneralResult<ProductDto>.Success(productDto, "Product updated successfully.");


        }

        public async Task<GeneralResult<string>> UpdateProductImageAsync(int id, UploadFileRequest request, string baseUrl, string schema, string host)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return GeneralResult<string>.NotFound("Product not found");

            var result = await _fileService.UploadFileAsync(request, baseUrl, schema, host);

            if (result.IsSuccess)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    _fileService.DeleteFile(product.ImageUrl, baseUrl);
                }

                product.ImageUrl = result.Data;
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }
    }
}
