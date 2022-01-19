using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
   public class SalesRequestUpdateParam
    {
        public List<SalesRequestDetailsUpdateParam> ModifiedDetails { get; set; }
        public List<SalesRequestDetailsUpdateParam> DeletedDetails { get; set; }
        public List<SalesRequestDetailsUpdateParam> AddedDetails { get; set; }
        public int ID { get; set; }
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
