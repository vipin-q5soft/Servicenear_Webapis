using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
  public  class InvoicePaymentParam:SecurityKeyParam
    {
        public int BranchId { get; set; }
        public float Amount { get; set; }
        public string InvoiceDate { get; set; }

    }
}
