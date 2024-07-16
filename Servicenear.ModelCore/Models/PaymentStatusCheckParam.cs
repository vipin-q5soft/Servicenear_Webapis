using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class PaymentStatusCheckParam
    {
        public string PaymentReffId { get; set; }
        public int CreatedBy { get; set; }
        public int BranchId { get; set; }
    }
}
