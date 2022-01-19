using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class OrderDetailModel
    {
        public int orderdetailID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string SellerName { get; set; }
        public string Image { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float MRP { get; set; }
        public float TotalPrice { get; set; }
    }
}
