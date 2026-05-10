using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCrepee.Application.DTOs
{
    public class CreateProductVariantDto
    {
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public int Price { get; set; }
        public bool IsActive { get; set; }
        public int ProductId { get; set; }
    }
}
