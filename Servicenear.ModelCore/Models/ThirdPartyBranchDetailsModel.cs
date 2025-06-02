using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyBranchDetailsModel
    {
        public int PaymentThirdPartyId { get; set; }
        public string BranchName { get; set; }
        public string ContactNo { get; set; }
        public bool IsShop { get; set; }
    }
}
