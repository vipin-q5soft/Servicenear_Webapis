using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class PaymentStatusParam
    {
        public int WorkOrderId { get; set; }
        public string PaymentStatus { get; set; }
        //public float PartialAmount { get; set; }
        public int UpdatedBy { get; set; }

    }
}
