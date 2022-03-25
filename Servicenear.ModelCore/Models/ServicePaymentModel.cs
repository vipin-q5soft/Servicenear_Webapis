using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class ServicePaymentModel
    {
        public string Manufacture { get; set; }
        public string ModelName { get; set; }
        public string ContactPerson { get; set; }
        public string ServiceCost { get; set; }
        public DateTime DeliveryDate { get; set; }
    
        public string Comments { get; set; }
        public string WorkCode { get; set; }
        public string IMEI { get; set; }
        public string AdvanceServiceCost { get; set; }
        public string ShopName { get; set; }
    }
}
