using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class PaymentDetailsParamForThirdPartyBilling : SellerAuthParam
    {
        public int SellerID { get; set; }
        public int OrderID { get; set; }
        public string OrderNumber { get; set; }
        public int UserID { get; set; }
    }
}
