using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderReturnModel
    {
        public string WorkCode { get; set; }
        public string InternalWorkCode { get; set; }
        public string WhatsappMessage { get; set; }
        public string CustomerContact { get; set; }
    }
}
