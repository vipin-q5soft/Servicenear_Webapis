using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class JobIDModel
    {
        public int JobID { get; set; }
        public string JobNumber { get; set; }
        public bool IsUsedDevice { get; set; }
        public int SellerID { get; set; }
    }
}
