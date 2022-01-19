using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class IDForUpdateParam
    {

        public int ID { get; set; }
        public Boolean Status { get; set; }
        public int UpdatedBy { get; set; }
        public int SellerID { get; set; }
    }
}
