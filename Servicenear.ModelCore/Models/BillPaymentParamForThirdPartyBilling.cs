using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class BillPaymentParamForThirdPartyBilling : SellerAuthParam
    {
        public string OrderID { get; set; } = "0";
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public bool IsForSubscription { get; set; } = false;
        public string TempAuthKey { get; set; }
    }
}
