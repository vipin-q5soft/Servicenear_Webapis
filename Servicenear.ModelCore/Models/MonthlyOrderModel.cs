using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class MonthlyOrderModel
    {
        public  string MName { get; set; }
        public int CustomerOrderCount { get; set; }
        public int ShopOrderCount { get; set; }
        public int TotalOrderCount { get; set; }
    }
}
