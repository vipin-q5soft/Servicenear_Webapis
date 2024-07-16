using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ServicenearUsageBillModel
    {
        public string BranchName { get; set; }
        public float PendingBillAmount { get; set; }
        public int BranchId { get; set; }

    }
}
