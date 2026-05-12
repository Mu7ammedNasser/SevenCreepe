using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCreppe.Infrastructure.Options
{
    public class KashierOptions
    {
    
        public const string SectionName = "KashierSettings";

        public bool IsTestMode { get; set; }
        public string MerchantCode { get; set; } = string.Empty;

        // Test mode properties
        public string TestApiKey { get; set; } = string.Empty;
        public string TestSecret { get; set; } = string.Empty;  
        public string TestBaseUrl { get; set; } = string.Empty;


        // Optional: Live mode properties for future use
        public string LiveApiKey { get; set; } = string.Empty;
        public string LiveSecret { get; set; } = string.Empty;
        public string LiveBaseUrl { get; set; } = string.Empty;


    }
}
