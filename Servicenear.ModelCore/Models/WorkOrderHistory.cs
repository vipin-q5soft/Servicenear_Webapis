using System.Collections.Generic;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderHistory
    {
        public WorkOrderHistory()
        {
            History = new List<WorkOrderModel>();
        }
        public WorkOrderModel WorkOrder { get; set; }

        public IEnumerable<WorkOrderModel> History { get; set; }
    }
}
