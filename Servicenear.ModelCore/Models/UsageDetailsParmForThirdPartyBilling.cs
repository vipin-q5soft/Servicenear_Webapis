using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UsageDetailsParmForThirdPartyBilling
    {
        public int BranchId { get; set; }
        public int ProductId { get; set; }
        public int UsedCount { get; set; }
        public string SubscriptionType { get; set; }
        public string SubscriptionName { get; set; }
    }
}
