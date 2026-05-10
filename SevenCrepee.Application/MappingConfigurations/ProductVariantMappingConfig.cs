using Mapster;
using SevenCreepe.Domain;
using SevenCrepee.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCrepee.Application.MappingConfigurations
{
    public class ProductVariantMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Entity → DTO
            config.NewConfig<ProductVariant, ProductVariantDto>();

        // CreateDto → Entity
        config.NewConfig<CreateProductVariantDto, ProductVariant>()
            .Ignore(dest => dest.Id)     
            .Ignore(dest => dest.Product);  

        // UpdateDto → Entity
        config.NewConfig<UpdateProductVariantDto, ProductVariant>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.ProductId)
            .Ignore(dest => dest.Product);

        
        }
    }
}
