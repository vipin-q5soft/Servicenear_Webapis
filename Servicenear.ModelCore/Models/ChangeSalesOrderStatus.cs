using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
  public  class ChangeSalesOrderStatus
    {
        public int ID { get; set; }
        public string OrderStatus { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
