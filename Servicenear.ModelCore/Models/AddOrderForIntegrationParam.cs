using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class AddOrderForIntegrationParam : SellerAuthParam
    {
        public int CreatedBy { get; set; }
        public OrderParamForThirdPartyBilling orderHeader { get; set; }
        public List<CartParamThirdPartyBilling> orderDetails { get; set; }
    }
}
