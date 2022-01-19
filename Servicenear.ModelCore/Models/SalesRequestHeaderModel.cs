using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class SalesRequestHeaderModel
    {
        public int Id { get; set; }
        public int SellerID { get; set; }
        public float AgentId { get; set; }
        public string AgentName { get; set; }
        public string AgentContact { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public string OrderStatus { get; set; }
        public float TotalPrice { get; set; }
        public float Discount { get; set; }
        public string ProductNames { get; set; }

        public DateTime CreatedOn { get; set; }
        public int ProductsCount { get; set; }

        public string Discounts { get; set; }
        
    }
}
