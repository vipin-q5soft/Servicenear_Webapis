using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyBillingPaymentSearchParam : SellerAuthParam
    {
        public int SellerId { get; set; }
        public string OrderNumber { get; set; }
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public int PaymentId { get; set; }
    }
}
