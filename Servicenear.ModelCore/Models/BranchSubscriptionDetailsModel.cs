using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class BranchSubscriptionDetailsModel
    {
        public int PaymentThirdPartyId { get; set; }
        public string SubscriptionDetailsJson { get; set; }

    }
    public class BranchSubscriptionDetailsJsonModel
    {
        public string feature { get; set; }
        public string value { get; set; }
    }

}
