using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class CustomerBill
    {
        public BillHeaderModel billHeader { get; set; }
        public IEnumerable<BillDetailModel> billDetails { get; set; }
    }
}
