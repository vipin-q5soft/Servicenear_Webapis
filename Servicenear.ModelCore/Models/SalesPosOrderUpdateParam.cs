using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class SalesPosOrderUpdateParam
    {
        public int WorkOrderId { get; set; }
        public string SalesPosOrderId { get; set; }
        public string PaymentStatus { get; set; } = "New";
        public int UpdatedBy { get; set; }
    }
}
