using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCrepee.Application.DTOs
{
    public record CartItemDto
    (
         int Id ,
         int CartId ,
             int ProductId ,
         int? VariantId,
             int Quantity ,
         decimal UnitPrice ,
         string? Note ,
        IEnumerable<CartItemExtraDto> Extras

    );
    
}
