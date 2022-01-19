using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class SalesRequestParam
    {
        public List<SalesRequestDetailParam> ProductDetails { get; set; }
        public int CreatedBy { get; set; }
        public int SellerID { get; set; }
        public int AgentID { get; set; }
        public string AgentName { get; set; }
        public string AgentContact { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public string TotalPrice { get; set; }
        public string Discount { get; set; }
    }
}
