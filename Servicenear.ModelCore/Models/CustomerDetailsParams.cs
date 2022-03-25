using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class CustomerDetailsParams
    {

       public int ID { get; set; }
        public string MobileNumber { get; set; }
        public string CustomerName { get; set; }
        public bool Sent { get; set; }
        public bool Delivered { get; set; }
        

    }
}
