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
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GeneralResult<IEnumerable<ProductDto>>> GetAllProductsAsync()
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult<IEnumerable<ProductDto>>.Failure($"Error retrieving products: {ex.Message}");
            }
        }

        public async Task<GeneralResult<IEnumerable<ProductDto>>> GetActiveProductsAsync()
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult<IEnumerable<ProductDto>>.Failure($"Error retrieving active products: {ex.Message}");
            }
        }

        public async Task<GeneralResult<ProductDto>> GetProductByIdAsync(int id)
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult<ProductDto>.Failure($"Error retrieving product: {ex.Message}");
            }


        }
        public async Task<GeneralResult<ProductDto>> CreateProductAsync(CreateProductDto createProductDto)
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult<ProductDto>.Failure($"Error creating product: {ex.Message}");
            }
        }

        public async Task<GeneralResult> DeleteProductAsync(int id)
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult.Failure($"Error deleting product: {ex.Message}");
            }
        }
        public async Task<GeneralResult<ProductDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            try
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
            catch (Exception ex)
            {
                return GeneralResult<ProductDto>.Failure($"Error updating product: {ex.Message}");
            }
        }
    }
}
