using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class DeliveryAddressModel
    {
        public int ID { get; set; }
        public string ContactName { get; set; }
        public string ContactNo { get; set; }
        public string Address { get; set; }
        public string Place { get; set; }
        public string PinCode { get; set; }
        public string Landmark { get; set; }
    }
}
