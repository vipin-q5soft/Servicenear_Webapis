using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SalesRequestDetailsModel
    {
        public int DetailId { get; set; }
        public int ProductId { get; set; }
        public string Image { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ItemVariants { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float MRP { get; set; }
        public float TotalPrice { get; set; }
        public float Discount { get; set; }
    }
}
