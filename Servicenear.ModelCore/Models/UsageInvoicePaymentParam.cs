using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
  public  class UsageInvoicePaymentParam:SecurityKeyParam
    {
        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public double Amount { get; set; }
        public int CreatedBy { get; set; }
        
        public string PaymentMonth { get; set; }
    }
}
