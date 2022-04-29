using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class StaffDeleteModel:SecurityKeyParam
    {
        public string ID { get; set; }
     
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
    }
}
