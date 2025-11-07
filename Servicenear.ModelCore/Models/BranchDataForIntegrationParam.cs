using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class BranchDataForIntegrationParam
    {
        public bool SkipSellerRegistration { get; set; }
        public bool SkipUserRegistration { get; set; }
        public bool SkipShopRegistration { get; set; }
        public int BranchId { get; set; }
        public string SellerUUID { get; set; }
    }
}
