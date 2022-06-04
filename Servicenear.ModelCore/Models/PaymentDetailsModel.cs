using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class PaymentDetailsModel
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchPlace { get; set; }
        public float BillAmount { get; set; }
        public float PaidAmount { get; set; }
        public float ToPay { get; set; }
    }
}
