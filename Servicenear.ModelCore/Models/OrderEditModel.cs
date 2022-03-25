using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class OrderEditModel
    {
        public OrderHeaderModel header { get; set; }
        public IEnumerable<OrderDetailModel> details { get; set; }
    }
}
