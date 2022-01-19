using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class AnonymousOrderDetails
    {
        public int ID { get; set; }
        public string PhoneNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string OrderNumber { get; set; }
        public float TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public int CreatedBy { get; set; }
        public int SellerID { get; set; }


    }
}
