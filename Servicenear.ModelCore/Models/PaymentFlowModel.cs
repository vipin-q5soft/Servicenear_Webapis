using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class PaymentFlowModel
    {
        public float ApprovedAmount { get; set; }
        public float Payment { get; set; }
        public float Cost { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
    }
}
