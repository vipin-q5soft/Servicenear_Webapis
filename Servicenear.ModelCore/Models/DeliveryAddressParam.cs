using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class DeliveryAddressParam
    {
      
        public int UserID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryPlace { get; set; }
        public string DeliveryLandMark { get; set; }
        public string DeliveryPincode { get; set; }
        public int CreatedBy { get; set; }
        
    }
}
