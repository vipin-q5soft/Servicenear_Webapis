using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class OrderSearchParam:DateFilter
    {

    
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }
        public string Keyword { get; set; }
        public int AgentID { get; set; }
        public string OrderStatus { get; set; }
        public int ProductId { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }

    }
}
