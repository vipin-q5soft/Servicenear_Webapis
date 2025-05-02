using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class UsageParam
    {
        public int BranchId { get; set; }
        public string SubscriptionName { get; set; }
        public string SubscriptionForMonth { get; set; }
        public int CreatedBy { get; set; }
    }
}
