using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCreepe.Domain
{
    public class Category
    {
        // properties
        public int Id { get; set; }
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public bool IsActive { get; set; }=true;
        public string? ImageUrl { get; set; }

        // relations
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
