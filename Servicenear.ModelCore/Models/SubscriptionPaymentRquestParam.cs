using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class SubscriptionPaymentRquestParam
    {
        public int BranchId { get; set; }
        public float SubscriptionAmount { get; set; }
        public string PaymentReffId { get; set; }
        public string PaymentStatus { get; set; }
    }
}
