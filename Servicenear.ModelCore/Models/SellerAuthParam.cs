using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class SellerAuthParam : DateFilter
    {
        public string SellerName { get; set; }
        public string SellerUnique { get; set; }
        public string SellerContact { get; set; }
        public string SellerGeneratedSha { get; set; }
    }
}
