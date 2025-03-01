using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class OrderParamForThirdPartyBilling

    {

        public int UserID { get; set; }
        public float TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public int CreatedBy { get; set; }
        public string PaymentType { get; set; }
        public string PaymentPartnerID { get; set; }

    }
}
