using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class InvoicePaymentModel
    {
        public int ID { get; set; }
        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public string InvoiceDate { get; set; }
        public long CreatedOn { get; set; }
        public float AmountPaid { get; set; }
    }
}
