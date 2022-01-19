using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public   class WorkOrderModelWithTotal
    {
        public List<WorkOrderModel> WorkOrders { get; set; }
        public int TotalOrderCount { get; set; }
    }
}
