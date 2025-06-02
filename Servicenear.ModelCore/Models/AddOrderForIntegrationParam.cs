using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class AddOrderForIntegrationParam : SellerAuthParam
    {
        public int CreatedBy { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public int UserId { get; set; }
        //public ThirdPartyBillingOrderParam orderHeader { get; set; }
        public List<CartParamThirdPartyBilling> orderDetails { get; set; }
    }
}
