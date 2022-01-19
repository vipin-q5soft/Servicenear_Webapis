using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
  public  class SalesRequestDetailsUpdateParam
    {
        public int DetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float MRP { get; set; }
        public float TotalPrice { get; set; }
        public float Discount { get; set; }
    }
}
