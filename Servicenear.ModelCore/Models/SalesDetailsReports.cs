using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class SalesDetailsReports
    {
        public string BillNo { get; set; }
        public string DeliveryDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string ItemCount { get; set; }
        public float TotalAmount { get; set; }
        public float AppliedDiscount { get; set; }
        public string AppliedPromocode { get; set; }
    }
}
