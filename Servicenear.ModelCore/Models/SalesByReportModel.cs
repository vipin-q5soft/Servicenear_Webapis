using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class SalesByReportModel
    {
        public string BillNo { get; set; }
        public string CustomerName { get; set; }
        public string StudentName { get; set; }
        public string SellerName { get; set; }
        public string ProductName { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ItemCount { get; set; }
        public float TotalPrice { get; set; }
    }
}
