using Mapster;
using SevenCreepe.Domain;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.MappingConfigurations
{
    public class ProductMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Product, ProductDto>()
                .Map(dest => dest.CategoryDto, src => src.Category)
                .Map(dest => dest.VariantDtos, src => src.Variants);
        }
    }
}
